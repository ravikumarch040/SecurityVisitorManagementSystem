# Developer Onboarding Guide

Welcome to the Security & Visitor Management System development team! This guide will help you get up and running with the VMS codebase, development environment, and team processes.

## Quick Start Checklist

### Pre-Requisites Setup (Day 1)

- [ ] **Hardware Requirements Met**
  - 16GB+ RAM recommended
  - 100GB+ free disk space
  - Multi-core processor (Intel i5/AMD Ryzen 5 or better)
  
- [ ] **Accounts Created**
  - GitHub account with team repository access
  - Company Slack workspace access
  - Docker Hub account
  - Development environment credentials

- [ ] **Essential Tools Installed**
  - Git (latest version)
  - Docker Desktop
  - Your preferred IDE (VS Code, Visual Studio, JetBrains)
  - Node.js 18+ (for frontend development)
  - .NET 8 SDK

### Environment Setup (Day 1-2)

- [ ] **Repository Access**
  - Clone main repository
  - Set up SSH keys for GitHub
  - Verify repository access and permissions

- [ ] **Local Development Environment**
  - Run Docker containers (PostgreSQL, Redis)
  - Start backend API successfully
  - Start frontend application successfully
  - Complete health check verification

- [ ] **Team Integration (Day 2-3)**
  - Meet team members (scheduled by manager)
  - Join relevant Slack channels
  - Attend first daily standup
  - Schedule pairing session with assigned buddy

---

## Development Environment Setup

### 1. Prerequisites Installation

#### Install Git
```bash
# macOS (using Homebrew)
brew install git

# Windows (using Chocolatey)
choco install git

# Ubuntu/Debian
sudo apt update && sudo apt install git
```

#### Install Docker Desktop
1. Download from [docker.com](https://www.docker.com/products/docker-desktop)
2. Install and start Docker Desktop
3. Verify installation:
```bash
docker --version
docker-compose --version
```

#### Install .NET 8 SDK
1. Download from [Microsoft .NET](https://dotnet.microsoft.com/download/dotnet/8.0)
2. Install for your operating system
3. Verify installation:
```bash
dotnet --version
# Should show 8.0.x
```

#### Install Node.js 18+
1. Download from [nodejs.org](https://nodejs.org/) or use a version manager:
```bash
# Using nvm (recommended)
nvm install 18
nvm use 18

# Verify installation
node --version
npm --version
```

### 2. Repository Setup

#### Clone the Repository
```bash
# Clone the main repository
git clone git@github.com:company/visitor-management-system.git
cd visitor-management-system

# Set up Git configuration (if not done globally)
git config user.name "Your Name"
git config user.email "your.email@company.com"
```

#### Verify Repository Structure
```
SecurityVisitorManagementSystem/
├── src/
│   ├── Backend/           # .NET 8 API and services
│   └── Frontend/          # React + TypeScript application
├── tests/                 # Test projects
├── infrastructure/        # Docker and deployment configs
├── docs/                  # Project documentation (this wiki)
├── docker-compose.yml     # Development environment
└── README.md             # Getting started guide
```

### 3. Environment Configuration

#### Set Up Environment Variables
```bash
# Copy example environment file
cp .env.example .env

# Edit .env file with your local settings
# Most default values should work for local development
```

#### Example .env Configuration
```bash
# Database Configuration
POSTGRES_DB=vms_db
POSTGRES_USER=vms_user
POSTGRES_PASSWORD=vms_password

# Redis Configuration
REDIS_URL=localhost:6379

# JWT Configuration (development only)
JWT_SECRET=development-secret-key-32-chars-minimum-length
JWT_ISSUER=VMS-Dev
JWT_AUDIENCE=VMS-Dev-Client

# Email Configuration (development - optional)
EMAIL_SMTP_HOST=localhost
EMAIL_SMTP_PORT=1025
EMAIL_ENABLE_SSL=false

# Frontend Configuration
VITE_API_URL=http://localhost:5000/api
```

### 4. Start Development Environment

#### Start Infrastructure Services
```bash
# Start PostgreSQL and Redis containers
docker-compose up postgres redis -d

# Verify containers are running
docker-compose ps

# Check logs if needed
docker-compose logs postgres redis
```

#### Start Backend API
```bash
# Navigate to API project
cd src/Backend/VMS.API

# Restore dependencies
dotnet restore

# Apply database migrations
dotnet ef database update

# Start the API
dotnet run

# API should be available at http://localhost:5000
# Swagger UI available at http://localhost:5000/swagger
```

#### Start Frontend Application
```bash
# Open new terminal tab/window
cd src/Frontend/vms-frontend

# Install dependencies
npm install

# Start development server
npm run dev

# Frontend should be available at http://localhost:5173
```

### 5. Verify Installation

#### Health Check Script
```bash
#!/bin/bash
echo "=== VMS Development Environment Health Check ==="

# Check backend API
echo "1. Checking backend API..."
curl -f http://localhost:5000/health && echo " ✅ Backend API healthy" || echo " ❌ Backend API failed"

# Check frontend
echo "2. Checking frontend..."
curl -f http://localhost:5173 && echo " ✅ Frontend accessible" || echo " ❌ Frontend failed"

# Check database connection
echo "3. Checking database..."
docker exec vms-postgres pg_isready -U vms_user -d vms_db && echo " ✅ Database healthy" || echo " ❌ Database failed"

# Check Redis
echo "4. Checking Redis..."
docker exec vms-redis redis-cli ping && echo " ✅ Redis healthy" || echo " ❌ Redis failed"

echo "Health check completed!"
```

#### Test API Endpoints
```bash
# Test health endpoint
curl http://localhost:5000/health

# Test authentication (should return 400 - expected for empty body)
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{}'

# If you see JSON error responses, the API is working correctly
```

---

## Development Workflow

### 1. Git Workflow

#### Branch Strategy
We use **Git Flow** with the following branch types:

```mermaid
graph LR
    MAIN[main] --> DEVELOP[develop]
    DEVELOP --> FEATURE[feature/ticket-123-description]
    DEVELOP --> HOTFIX[hotfix/critical-bug-fix]
    FEATURE --> DEVELOP
    HOTFIX --> MAIN
    HOTFIX --> DEVELOP
```

#### Creating a Feature Branch
```bash
# Make sure you're on develop and up to date
git checkout develop
git pull origin develop

# Create feature branch
git checkout -b feature/VMS-123-add-visitor-photos

# Work on your changes...
git add .
git commit -m "Add visitor photo upload functionality"

# Push branch
git push origin feature/VMS-123-add-visitor-photos

# Create pull request through GitHub UI
```

#### Commit Message Format
```
<type>(<scope>): <description>

[optional body]

[optional footer]
```

**Examples:**
```bash
git commit -m "feat(api): add visitor photo upload endpoint"
git commit -m "fix(ui): resolve check-in form validation issue"
git commit -m "docs(readme): update development setup instructions"
git commit -m "test(integration): add visitor workflow tests"
```

**Types:**
- `feat`: New feature
- `fix`: Bug fix
- `docs`: Documentation changes
- `style`: Code style changes (formatting, etc.)
- `refactor`: Code refactoring
- `test`: Adding or updating tests
- `chore`: Maintenance tasks

### 2. Code Review Process

#### Before Creating a Pull Request
- [ ] Code follows team coding standards
- [ ] All tests pass locally
- [ ] No linting errors
- [ ] Documentation updated if needed
- [ ] Self-review completed

#### Pull Request Checklist
```markdown
## Description
Brief description of changes made.

## Type of Change
- [ ] Bug fix
- [ ] New feature
- [ ] Breaking change
- [ ] Documentation update

## Testing
- [ ] Unit tests added/updated
- [ ] Integration tests added/updated
- [ ] Manual testing completed
- [ ] Performance impact considered

## Checklist
- [ ] Code follows style guidelines
- [ ] Self-review completed
- [ ] Comments added for complex logic
- [ ] Documentation updated
- [ ] No breaking changes (or properly documented)
```

#### Code Review Guidelines

**As a Reviewer:**
- Be constructive and specific in feedback
- Ask questions to understand the approach
- Suggest improvements with explanations
- Approve when ready or request changes with clear next steps

**As an Author:**
- Respond to all review comments
- Make requested changes or provide justification
- Re-request review after addressing feedback
- Thank reviewers for their time and suggestions

### 3. Testing Approach

#### Running Tests Locally

```bash
# Backend tests
cd src/Backend
dotnet test

# Frontend tests
cd src/Frontend/vms-frontend
npm test

# Integration tests (requires running infrastructure)
cd tests/VMS.IntegrationTests
dotnet test
```

#### Writing Unit Tests

**Backend Example (C#):**
```csharp
[TestFixture]
public class VisitorServiceTests
{
    private Mock<IVisitorRepository> _mockRepository;
    private VisitorService _service;

    [SetUp]
    public void Setup()
    {
        _mockRepository = new Mock<IVisitorRepository>();
        _service = new VisitorService(_mockRepository.Object);
    }

    [Test]
    public async Task CreateVisitor_WithValidData_ShouldReturnSuccess()
    {
        // Arrange
        var visitor = new CreateVisitorRequest("John", "Doe", "john@example.com");
        _mockRepository.Setup(r => r.AddAsync(It.IsAny<Visitor>()))
                      .ReturnsAsync(new Visitor { Id = Guid.NewGuid() });

        // Act
        var result = await _service.CreateVisitorAsync(visitor);

        // Assert
        result.IsSuccess.Should().BeTrue();
        _mockRepository.Verify(r => r.AddAsync(It.IsAny<Visitor>()), Times.Once);
    }
}
```

**Frontend Example (TypeScript):**
```typescript
describe('VisitorForm', () => {
  it('should submit form with valid data', async () => {
    // Arrange
    const mockOnSubmit = vi.fn();
    render(<VisitorForm onSubmit={mockOnSubmit} />);
    
    // Act
    await userEvent.type(screen.getByLabelText(/first name/i), 'John');
    await userEvent.type(screen.getByLabelText(/last name/i), 'Doe');
    await userEvent.click(screen.getByRole('button', { name: /submit/i }));
    
    // Assert
    expect(mockOnSubmit).toHaveBeenCalledWith({
      firstName: 'John',
      lastName: 'Doe'
    });
  });
});
```

---

## Architecture Understanding

### System Overview

The VMS follows **Clean Architecture** principles with clear separation between layers:

```mermaid
graph TB
    subgraph UI[Presentation Layer]
        REACT[React Frontend]
        API[ASP.NET Core API]
    end
    
    subgraph APP[Application Layer]
        CQRS[Commands & Queries]
        HANDLERS[Handlers]
        SERVICES[Application Services]
    end
    
    subgraph DOMAIN[Domain Layer]
        ENTITIES[Entities]
        VALUEOBJS[Value Objects]
        EVENTS[Domain Events]
    end
    
    subgraph INFRA[Infrastructure Layer]
        EF[Entity Framework]
        REDIS_INFRA[Redis Cache]
        EMAIL[Email Service]
        FILES[File Storage]
    end
    
    REACT --> API
    API --> CQRS
    CQRS --> HANDLERS
    HANDLERS --> DOMAIN
    HANDLERS --> INFRA
```

### Key Patterns and Concepts

#### 1. CQRS (Command Query Responsibility Segregation)
```csharp
// Command (Write operation)
public record CreateVisitCommand(
    Guid TenantId,
    string HostUserId,
    string VisitorName,
    string VisitorEmail,
    Guid LocationId
);

// Query (Read operation)  
public record GetCurrentVisitorsQuery(Guid? LocationId);

// Handler
public class CreateVisitHandler : IRequestHandler<CreateVisitCommand, Result<VisitDto>>
{
    public async Task<Result<VisitDto>> Handle(CreateVisitCommand request, CancellationToken cancellationToken)
    {
        // Implementation here
    }
}
```

#### 2. Multi-Tenancy Pattern
```csharp
// All tenant entities inherit TenantId
public abstract class TenantEntity : BaseEntity
{
    public Guid TenantId { get; set; }
}

// Global query filter ensures tenant isolation
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<TenantEntity>()
        .HasQueryFilter(e => e.TenantId == _currentUserService.TenantId);
}
```

#### 3. Result Pattern (Error Handling)
```csharp
public class Result<T>
{
    public bool IsSuccess { get; }
    public T Value { get; }
    public string Error { get; }
    
    public static Result<T> Success(T value) => new(true, value, null);
    public static Result<T> Failure(string error) => new(false, default, error);
}

// Usage
public async Task<Result<Visit>> CreateVisitAsync(CreateVisitCommand command)
{
    if (string.IsNullOrEmpty(command.VisitorName))
        return Result<Visit>.Failure("Visitor name is required");
        
    var visit = new Visit { /* ... */ };
    await _repository.AddAsync(visit);
    
    return Result<Visit>.Success(visit);
}
```

### Frontend Architecture

#### State Management (Zustand)
```typescript
interface VisitorStore {
  visitors: Visitor[];
  selectedLocation: Location | null;
  loading: boolean;
  
  // Actions
  fetchVisitors: () => Promise<void>;
  setSelectedLocation: (location: Location | null) => void;
}

const useVisitorStore = create<VisitorStore>((set, get) => ({
  visitors: [],
  selectedLocation: null,
  loading: false,
  
  fetchVisitors: async () => {
    set({ loading: true });
    try {
      const visitors = await api.getVisitors();
      set({ visitors, loading: false });
    } catch (error) {
      set({ loading: false });
      throw error;
    }
  },
  
  setSelectedLocation: (location) => set({ selectedLocation: location }),
}));
```

#### API Integration (React Query)
```typescript
// Custom hook for API calls
export const useVisitors = (locationId?: string) => {
  return useQuery({
    queryKey: ['visitors', locationId],
    queryFn: () => api.getVisitors(locationId),
    refetchInterval: 30000, // Refresh every 30 seconds
  });
};

// Usage in component
const VisitorDashboard: React.FC = () => {
  const { data: visitors, isLoading, error } = useVisitors();
  
  if (isLoading) return <LoadingSpinner />;
  if (error) return <ErrorMessage error={error} />;
  
  return (
    <div>
      {visitors?.map(visitor => (
        <VisitorCard key={visitor.id} visitor={visitor} />
      ))}
    </div>
  );
};
```

---

## Common Development Tasks

### Adding a New Feature

#### 1. Backend API Endpoint

```csharp
// 1. Create command/query
public record UpdateVisitorCommand(
    Guid VisitorId, 
    string FirstName, 
    string LastName, 
    string Email
) : IRequest<Result<VisitorDto>>;

// 2. Create handler
public class UpdateVisitorHandler : IRequestHandler<UpdateVisitorCommand, Result<VisitorDto>>
{
    private readonly IVisitorRepository _repository;
    private readonly IMapper _mapper;

    public UpdateVisitorHandler(IVisitorRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<VisitorDto>> Handle(UpdateVisitorCommand request, CancellationToken cancellationToken)
    {
        var visitor = await _repository.GetByIdAsync(request.VisitorId);
        if (visitor == null)
            return Result<VisitorDto>.Failure("Visitor not found");

        visitor.UpdateDetails(request.FirstName, request.LastName, request.Email);
        await _repository.UpdateAsync(visitor);

        var dto = _mapper.Map<VisitorDto>(visitor);
        return Result<VisitorDto>.Success(dto);
    }
}

// 3. Add controller endpoint
[HttpPut("{id}")]
[Authorize]
public async Task<IActionResult> UpdateVisitor(Guid id, [FromBody] UpdateVisitorRequest request)
{
    var command = new UpdateVisitorCommand(id, request.FirstName, request.LastName, request.Email);
    var result = await _mediator.Send(command);
    
    if (result.IsFailure)
        return BadRequest(new { error = result.Error });
        
    return Ok(result.Value);
}
```

#### 2. Frontend Integration

```typescript
// 1. Add API function
export const updateVisitor = async (id: string, visitor: UpdateVisitorRequest): Promise<VisitorDto> => {
  const response = await api.put(`/visitors/${id}`, visitor);
  return response.data;
};

// 2. Create mutation hook
export const useUpdateVisitor = () => {
  const queryClient = useQueryClient();
  
  return useMutation({
    mutationFn: ({ id, visitor }: { id: string; visitor: UpdateVisitorRequest }) =>
      updateVisitor(id, visitor),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['visitors'] });
      toast.success('Visitor updated successfully');
    },
    onError: (error) => {
      toast.error(`Failed to update visitor: ${error.message}`);
    },
  });
};

// 3. Use in component
const EditVisitorForm: React.FC<{ visitor: Visitor }> = ({ visitor }) => {
  const updateMutation = useUpdateVisitor();
  
  const handleSubmit = (data: UpdateVisitorRequest) => {
    updateMutation.mutate({ id: visitor.id, visitor: data });
  };
  
  return (
    <form onSubmit={handleSubmit}>
      {/* Form fields */}
    </form>
  );
};
```

### Database Migrations

#### Creating a New Migration

```bash
# Navigate to API project
cd src/Backend/VMS.API

# Create migration
dotnet ef migrations add AddVisitorPhoneNumber

# Review generated migration files
# Located in: VMS.Infrastructure/Data/Migrations/

# Apply migration to local database
dotnet ef database update

# Check migration status
dotnet ef migrations list
```

#### Example Migration

```csharp
public partial class AddVisitorPhoneNumber : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "PhoneNumber",
            table: "Visitors",
            type: "character varying(50)",
            maxLength: 50,
            nullable: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "PhoneNumber",
            table: "Visitors");
    }
}
```

### Adding Configuration Options

#### Backend Configuration

```csharp
// 1. Add to appsettings.json
{
  "VisitorSettings": {
    "MaxPhotoSizeMB": 5,
    "AllowedPhotoFormats": ["jpg", "jpeg", "png"],
    "AutoCheckoutAfterHours": 24
  }
}

// 2. Create settings class
public class VisitorSettings
{
    public const string SectionName = "VisitorSettings";
    
    public int MaxPhotoSizeMB { get; set; } = 5;
    public string[] AllowedPhotoFormats { get; set; } = Array.Empty<string>();
    public int AutoCheckoutAfterHours { get; set; } = 24;
}

// 3. Register in Program.cs
builder.Services.Configure<VisitorSettings>(
    builder.Configuration.GetSection(VisitorSettings.SectionName));

// 4. Use in service
public class VisitorService
{
    private readonly VisitorSettings _settings;
    
    public VisitorService(IOptions<VisitorSettings> settings)
    {
        _settings = settings.Value;
    }
    
    public async Task<Result> UploadPhotoAsync(Stream photoStream, string fileName)
    {
        var fileSizeMB = photoStream.Length / (1024 * 1024);
        if (fileSizeMB > _settings.MaxPhotoSizeMB)
            return Result.Failure($"Photo size exceeds {_settings.MaxPhotoSizeMB}MB limit");
            
        // Process upload...
    }
}
```

#### Frontend Configuration

```typescript
// 1. Add to .env
VITE_MAX_PHOTO_SIZE_MB=5
VITE_ALLOWED_PHOTO_FORMATS=jpg,jpeg,png

// 2. Create config object
export const config = {
  api: {
    baseUrl: import.meta.env.VITE_API_URL || 'http://localhost:5000/api',
    timeout: 30000,
  },
  upload: {
    maxPhotoSizeMB: Number(import.meta.env.VITE_MAX_PHOTO_SIZE_MB) || 5,
    allowedPhotoFormats: import.meta.env.VITE_ALLOWED_PHOTO_FORMATS?.split(',') || ['jpg', 'jpeg', 'png'],
  },
} as const;

// 3. Use in components
const PhotoUpload: React.FC = () => {
  const handleFileSelect = (file: File) => {
    const fileSizeMB = file.size / (1024 * 1024);
    if (fileSizeMB > config.upload.maxPhotoSizeMB) {
      toast.error(`Photo size exceeds ${config.upload.maxPhotoSizeMB}MB limit`);
      return;
    }
    
    // Process upload...
  };
};
```

---

## Debugging and Troubleshooting

### Common Issues and Solutions

#### 1. Database Connection Issues

**Problem**: `Npgsql.NpgsqlException: Connection refused`

**Solutions**:
```bash
# Check if PostgreSQL container is running
docker-compose ps

# Restart PostgreSQL container
docker-compose restart postgres

# Check PostgreSQL logs
docker-compose logs postgres

# Verify connection string in .env file
cat .env | grep POSTGRES
```

#### 2. Frontend Build Errors

**Problem**: `Module not found` or `Cannot resolve dependency`

**Solutions**:
```bash
# Clear node_modules and reinstall
rm -rf node_modules package-lock.json
npm install

# Clear npm cache
npm cache clean --force

# Check for version conflicts
npm ls
```

#### 3. API Authentication Issues

**Problem**: `401 Unauthorized` responses

**Solutions**:
```bash
# Check JWT configuration in appsettings.json
# Ensure JWT secret is set and matches between environments

# Verify token in browser developer tools
# Check Authorization header format: "Bearer <token>"

# Test with curl
curl -H "Authorization: Bearer <token>" http://localhost:5000/api/visitors
```

### Debugging Tools and Techniques

#### Backend Debugging

```csharp
// Use structured logging
public class VisitorService
{
    private readonly ILogger<VisitorService> _logger;
    
    public async Task<Result<Visit>> CreateVisitAsync(CreateVisitCommand command)
    {
        _logger.LogInformation("Creating visit for visitor {VisitorName} at location {LocationId}", 
            command.VisitorName, command.LocationId);
            
        try
        {
            // Service logic...
            _logger.LogInformation("Successfully created visit {VisitId}", visit.Id);
            return Result<Visit>.Success(visit);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create visit for visitor {VisitorName}", command.VisitorName);
            return Result<Visit>.Failure("Failed to create visit");
        }
    }
}
```

#### Frontend Debugging

```typescript
// Use React Developer Tools
// Install browser extension for React DevTools

// Console debugging
const VisitorForm: React.FC = () => {
  const [formData, setFormData] = useState<FormData>({});
  
  // Debug state changes
  useEffect(() => {
    console.log('Form data changed:', formData);
  }, [formData]);
  
  // Debug API calls
  const handleSubmit = async (data: FormData) => {
    console.log('Submitting form:', data);
    try {
      const result = await api.createVisitor(data);
      console.log('API response:', result);
    } catch (error) {
      console.error('API error:', error);
    }
  };
};
```

### Performance Profiling

#### Backend Performance

```csharp
// Use diagnostic tools
public class VisitorController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetVisitors()
    {
        using var activity = Activity.StartActivity("GetVisitors");
        activity?.SetTag("operation", "get-visitors");
        
        var stopwatch = Stopwatch.StartNew();
        var visitors = await _service.GetVisitorsAsync();
        stopwatch.Stop();
        
        _logger.LogInformation("GetVisitors completed in {ElapsedMs}ms", stopwatch.ElapsedMilliseconds);
        
        return Ok(visitors);
    }
}
```

#### Frontend Performance

```typescript
// Use React Profiler
import { Profiler } from 'react';

const onRenderCallback = (id: string, phase: string, actualDuration: number) => {
  console.log(`${id} (${phase}) took ${actualDuration}ms`);
};

const App: React.FC = () => (
  <Profiler id="VisitorDashboard" onRender={onRenderCallback}>
    <VisitorDashboard />
  </Profiler>
);

// Measure component render times
// Use browser Performance tab
// Consider React.memo for expensive components
```

---

## Team Resources and Support

### Getting Help

#### Internal Resources

1. **Team Slack Channels**
   - `#vms-general` - General questions and discussions
   - `#vms-backend` - Backend-specific questions
   - `#vms-frontend` - Frontend-specific questions
   - `#vms-devops` - Infrastructure and deployment questions

2. **Documentation**
   - This wiki (comprehensive project documentation)
   - Code comments and README files
   - Architecture Decision Records (ADRs)
   - API documentation (Swagger UI)

3. **People to Contact**
   - **Buddy System**: You'll be assigned a team buddy for your first month
   - **Tech Lead**: Alex Chen - Technical architecture and complex issues
   - **Team Leads**: Component-specific questions and code reviews
   - **DevOps Lead**: Chris Anderson - Infrastructure and deployment issues

#### External Resources

1. **Technology Documentation**
   - [.NET 8 Documentation](https://docs.microsoft.com/en-us/dotnet/)
   - [React Documentation](https://reactjs.org/docs/)
   - [PostgreSQL Documentation](https://www.postgresql.org/docs/)
   - [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)

2. **Learning Resources**
   - Company learning platform (Pluralsight/Udemy)
   - Internal tech talks and lunch-and-learns
   - Industry conferences and meetups (with company support)

### Development Best Practices

#### Code Quality Standards

1. **Coding Standards**
   - Follow established code style (enforced by linters)
   - Write meaningful variable and function names
   - Keep functions small and focused
   - Add comments for complex business logic only

2. **Testing Standards**
   - Write unit tests for all new functions
   - Maintain >80% code coverage for new features
   - Add integration tests for critical workflows
   - Test error scenarios and edge cases

3. **Performance Standards**
   - API responses should be <500ms (95th percentile)
   - Frontend interactions should feel responsive
   - Optimize database queries (avoid N+1 problems)
   - Consider caching for frequently accessed data

#### Security Practices

1. **Authentication & Authorization**
   - Always validate user permissions in API endpoints
   - Never trust client-side validation alone
   - Use proper JWT token validation
   - Implement proper session management

2. **Data Protection**
   - Sanitize all user inputs
   - Use parameterized queries (prevent SQL injection)
   - Encrypt sensitive data at rest
   - Follow GDPR compliance guidelines

3. **Code Security**
   - Never commit secrets or passwords
   - Use environment variables for configuration
   - Regularly update dependencies
   - Follow security code review guidelines

### Career Development

#### Learning Opportunities

1. **Technical Skills**
   - Pair programming with senior developers
   - Code review participation
   - Architecture design discussions
   - Technology research and spikes

2. **Professional Development**
   - Conference attendance (company sponsored)
   - Internal presentation opportunities
   - Open source contribution time
   - Certification programs

#### Growth Path

1. **Junior Developer Focus**
   - Master core technologies (.NET, React, PostgreSQL)
   - Understand system architecture
   - Develop testing skills
   - Learn code review practices

2. **Mid-Level Developer Focus**
   - Lead feature development end-to-end
   - Mentor junior developers
   - Contribute to architecture decisions
   - Improve system performance and reliability

3. **Senior Developer Focus**
   - Design system architecture
   - Technical leadership and mentoring
   - Cross-team collaboration
   - Technology evaluation and selection

---

## First Month Goals

### Week 1: Foundation
- [ ] Complete environment setup
- [ ] Read system architecture documentation
- [ ] Understand multi-tenancy concept
- [ ] Complete first small bug fix or documentation update
- [ ] Attend all team meetings as observer

### Week 2: Exploration  
- [ ] Complete first feature implementation (with heavy mentoring)
- [ ] Understand testing approach and write your first tests
- [ ] Learn deployment process (observe production deployment)
- [ ] Complete security and compliance training
- [ ] Start participating actively in code reviews

### Week 3: Integration
- [ ] Complete medium-sized feature independently
- [ ] Lead daily standup once
- [ ] Contribute to sprint planning discussions
- [ ] Help with knowledge sharing (document something you learned)
- [ ] Start providing code review feedback to peers

### Week 4: Contribution
- [ ] Own a complete feature from requirements to deployment
- [ ] Present your work to the team
- [ ] Identify and propose improvement opportunities
- [ ] Complete onboarding feedback survey
- [ ] Set goals for your second month

---

## Quick Reference

### Essential Commands

```bash
# Start development environment
docker-compose up postgres redis -d
cd src/Backend/VMS.API && dotnet run
cd src/Frontend/vms-frontend && npm run dev

# Run tests
dotnet test                    # Backend tests
npm test                      # Frontend tests

# Database operations
dotnet ef migrations add MigrationName
dotnet ef database update

# Git workflow
git checkout develop
git pull origin develop
git checkout -b feature/VMS-123-description
# ... make changes ...
git add . && git commit -m "feat: description"
git push origin feature/VMS-123-description
```

### Important URLs

| Service | Local URL | Production URL |
|---------|-----------|----------------|
| **Backend API** | http://localhost:5000 | https://api.visitormanagement.com |
| **Frontend** | http://localhost:5173 | https://app.visitormanagement.com |
| **Swagger UI** | http://localhost:5000/swagger | N/A |
| **Hangfire Dashboard** | http://localhost:5000/hangfire | (Restricted) |

### Team Contacts

| Role | Name | Slack | Emergency |
|------|------|-------|-----------|
| **Tech Lead** | Alex Chen | @alex.chen | 📱 Available |
| **Backend Lead** | David Kim | @david.kim | 📱 Available |
| **Frontend Lead** | Emma Thompson | @emma.thompson | 📱 Available |
| **DevOps Lead** | Chris Anderson | @chris.anderson | 📱 On-call rotation |
| **Product Owner** | Sarah Johnson | @sarah.johnson | 📧 Email preferred |

### Emergency Procedures

#### System Issues
1. Check #vms-alerts Slack channel
2. Contact on-call engineer if critical
3. Document issue in Jira
4. Follow incident response procedures

#### Development Blockers
1. Ask your buddy or team lead
2. Post in appropriate Slack channel
3. Schedule pairing session if needed
4. Escalate to Tech Lead if urgent

---

**Welcome to the team! We're excited to have you join us in building the future of visitor management. Don't hesitate to ask questions – we're all here to help you succeed.** 🎉

<function_calls>
<invoke name="TodoWrite">
<parameter name="todos">[{"id": "onboarding-guide", "content": "Create comprehensive developer onboarding documentation", "status": "completed"}]