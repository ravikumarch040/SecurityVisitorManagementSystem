# Testing Strategy

This document outlines the comprehensive testing approach for the Security & Visitor Management System, covering test types, coverage goals, and quality assurance processes.

## Testing Overview

The VMS employs a multi-layered testing strategy following the testing pyramid principle, ensuring quality at every level from unit tests to end-to-end validation.

```mermaid
pyramid
    title Testing Pyramid
    
    "E2E Tests" : 5
    "Integration Tests" : 15  
    "Unit Tests" : 80
```

```mermaid
graph TB
    subgraph E2E[End-to-End Tests]
        BROWSER[Browser Tests]
        API_E2E[API Integration Tests]
        WORKFLOW[Business Workflow Tests]
    end
    
    subgraph INTEGRATION[Integration Tests] 
        DB_TEST[Database Tests]
        EXTERNAL[External Service Tests]
        COMPONENT[Component Integration]
    end
    
    subgraph UNIT[Unit Tests]
        DOMAIN[Domain Logic Tests]
        SERVICE[Service Tests]
        CONTROLLER[Controller Tests]
        UTIL[Utility Tests]
    end
    
    subgraph QUALITY[Quality Assurance]
        SECURITY[Security Testing]
        PERFORMANCE[Performance Testing]
        ACCESSIBILITY[Accessibility Testing]
    end
    
    E2E --> INTEGRATION
    INTEGRATION --> UNIT
    UNIT --> QUALITY
```

## Current Test Implementation

### Backend Testing (.NET)

#### Test Project Structure

```
tests/
├── VMS.UnitTests/
│   ├── Domain/
│   │   ├── Entities/
│   │   ├── Events/
│   │   └── ValueObjects/
│   ├── Application/
│   │   ├── Commands/
│   │   ├── Queries/
│   │   └── Services/
│   └── Infrastructure/
│       ├── Repositories/
│       ├── Services/
│       └── External/
├── VMS.IntegrationTests/
│   ├── API/
│   │   ├── AuthController/
│   │   ├── VisitsController/
│   │   └── DashboardController/
│   ├── Database/
│   └── Services/
└── VMS.E2ETests/
    ├── Workflows/
    ├── API/
    └── Performance/
```

#### Unit Test Coverage

**Current Status**: ✅ **Implemented**  
**Target Coverage**: 80%  
**Current Coverage**: ~75%

```csharp
// Example: Domain Entity Tests
[TestFixture]
public class VisitorTests
{
    [Test]
    public void CreateVisitor_WithValidData_ShouldSucceed()
    {
        // Arrange
        var firstName = "John";
        var lastName = "Doe";
        var email = "john.doe@example.com";
        
        // Act
        var visitor = Visitor.Create(firstName, lastName, email);
        
        // Assert
        visitor.Should().NotBeNull();
        visitor.FirstName.Should().Be(firstName);
        visitor.LastName.Should().Be(lastName);
        visitor.Email.Should().Be(email);
        visitor.FullName.Should().Be("John Doe");
    }
    
    [Test]
    public void CreateVisitor_WithInvalidEmail_ShouldThrow()
    {
        // Arrange
        var invalidEmail = "not-an-email";
        
        // Act & Assert
        Action act = () => Visitor.Create("John", "Doe", invalidEmail);
        act.Should().Throw<ArgumentException>()
           .WithMessage("Invalid email format");
    }
}

// Example: Application Service Tests
[TestFixture]
public class CreateVisitInvitationHandlerTests
{
    private Mock<IVisitorRepository> _visitorRepository;
    private Mock<IVisitRepository> _visitRepository;
    private Mock<IEmailService> _emailService;
    private CreateVisitInvitationHandler _handler;
    
    [SetUp]
    public void Setup()
    {
        _visitorRepository = new Mock<IVisitorRepository>();
        _visitRepository = new Mock<IVisitRepository>();
        _emailService = new Mock<IEmailService>();
        _handler = new CreateVisitInvitationHandler(
            _visitorRepository.Object,
            _visitRepository.Object,
            _emailService.Object);
    }
    
    [Test]
    public async Task Handle_WithValidCommand_ShouldCreateInvitation()
    {
        // Arrange
        var command = new CreateVisitInvitationCommand(
            Guid.NewGuid(), "host-123", "John", "Doe", 
            "john@example.com", null, "Test Company",
            Guid.NewGuid(), Guid.NewGuid(), "Meeting",
            DateTime.UtcNow.AddDays(1), null);
            
        _visitorRepository.Setup(x => x.GetByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync((Visitor)null);
        _visitRepository.Setup(x => x.AddAsync(It.IsAny<Visit>()))
            .Returns(Task.CompletedTask);
        _emailService.Setup(x => x.SendInvitationAsync(It.IsAny<Visitor>(), It.IsAny<Visit>()))
            .Returns(Task.CompletedTask);
        
        // Act
        var result = await _handler.Handle(command, CancellationToken.None);
        
        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        _visitRepository.Verify(x => x.AddAsync(It.IsAny<Visit>()), Times.Once);
        _emailService.Verify(x => x.SendInvitationAsync(It.IsAny<Visitor>(), It.IsAny<Visit>()), Times.Once);
    }
}
```

#### Integration Tests

**Current Status**: ✅ **Implemented**  
**Coverage**: Core API endpoints and database operations

```csharp
// Example: API Integration Test
[TestFixture]
public class VisitsControllerIntegrationTests : IntegrationTestBase
{
    [Test]
    public async Task CreateInvitation_WithValidData_ShouldReturn200()
    {
        // Arrange
        var client = await GetAuthenticatedClientAsync("TenantAdmin");
        var request = new CreateVisitInvitationRequest(
            "Jane", "Smith", "jane@example.com", "+1234567890",
            "External Corp", TestData.LocationId, TestData.VisitorTypeId,
            "Business meeting", DateTime.UtcNow.AddDays(1), null);
        
        // Act
        var response = await client.PostAsJsonAsync("/api/visits/invite", request);
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<CreateInvitationResponse>();
        result.Should().NotBeNull();
        result.VisitId.Should().NotBeEmpty();
        result.InvitationToken.Should().NotBeNullOrEmpty();
    }
    
    [Test]
    public async Task QrCheckIn_WithValidQr_ShouldReturn200()
    {
        // Arrange
        var client = GetAnonymousClient();
        var visit = await CreateTestVisitAsync();
        var qrCode = GenerateQrCode(visit.Id);
        var request = new QrCheckInRequest(qrCode, TestData.EntryPointId);
        
        // Act
        var response = await client.PostAsJsonAsync("/api/visits/kiosk/check-in/qr", request);
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        // Verify database state
        var updatedVisit = await GetVisitByIdAsync(visit.Id);
        updatedVisit.Status.Should().Be(VisitStatus.CheckedIn);
        updatedVisit.CheckInTime.Should().NotBeNull();
    }
}
```

### Frontend Testing (React/TypeScript)

#### Test Framework Setup

```javascript
// jest.config.js
module.exports = {
  testEnvironment: 'jsdom',
  setupFilesAfterEnv: ['<rootDir>/src/test/setup.ts'],
  moduleNameMapping: {
    '^@/(.*)$': '<rootDir>/src/$1'
  },
  collectCoverageFrom: [
    'src/**/*.{ts,tsx}',
    '!src/**/*.d.ts',
    '!src/main.tsx',
    '!src/test/**'
  ],
  coverageThreshold: {
    global: {
      branches: 70,
      functions: 70,
      lines: 70,
      statements: 70
    }
  }
};
```

#### Component Tests

**Current Status**: 🟡 **Partial Implementation**  
**Target Coverage**: 70%  
**Current Coverage**: ~45%

```typescript
// Example: Component Test
import { render, screen, fireEvent, waitFor } from '@testing-library/react';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { VisitorCheckInForm } from '../components/VisitorCheckInForm';
import { vi } from 'vitest';

describe('VisitorCheckInForm', () => {
  const mockOnSubmit = vi.fn();
  const queryClient = new QueryClient({
    defaultOptions: { queries: { retry: false } }
  });

  const renderComponent = (props = {}) => {
    return render(
      <QueryClientProvider client={queryClient}>
        <VisitorCheckInForm onSubmit={mockOnSubmit} {...props} />
      </QueryClientProvider>
    );
  };

  beforeEach(() => {
    mockOnSubmit.mockClear();
  });

  test('should render all form fields', () => {
    renderComponent();
    
    expect(screen.getByLabelText(/first name/i)).toBeInTheDocument();
    expect(screen.getByLabelText(/last name/i)).toBeInTheDocument();
    expect(screen.getByLabelText(/email/i)).toBeInTheDocument();
    expect(screen.getByLabelText(/company/i)).toBeInTheDocument();
  });

  test('should validate required fields', async () => {
    renderComponent();
    
    const submitButton = screen.getByRole('button', { name: /check in/i });
    fireEvent.click(submitButton);

    await waitFor(() => {
      expect(screen.getByText(/first name is required/i)).toBeInTheDocument();
      expect(screen.getByText(/last name is required/i)).toBeInTheDocument();
    });

    expect(mockOnSubmit).not.toHaveBeenCalled();
  });

  test('should submit form with valid data', async () => {
    renderComponent();
    
    fireEvent.change(screen.getByLabelText(/first name/i), {
      target: { value: 'John' }
    });
    fireEvent.change(screen.getByLabelText(/last name/i), {
      target: { value: 'Doe' }
    });
    fireEvent.change(screen.getByLabelText(/email/i), {
      target: { value: 'john.doe@example.com' }
    });

    const submitButton = screen.getByRole('button', { name: /check in/i });
    fireEvent.click(submitButton);

    await waitFor(() => {
      expect(mockOnSubmit).toHaveBeenCalledWith({
        firstName: 'John',
        lastName: 'Doe',
        email: 'john.doe@example.com',
        company: ''
      });
    });
  });
});
```

## Missing Test Coverage

### Critical Areas Needing Tests

#### 1. End-to-End Workflow Tests
**Status**: ❌ **Not Implemented**  
**Priority**: High

```typescript
// Needed: Complete visitor journey E2E tests
describe('Visitor Journey E2E', () => {
  test('Complete visitor lifecycle: invite → pre-register → check-in → check-out', async () => {
    // 1. Host creates invitation
    // 2. Visitor receives email and pre-registers
    // 3. Visitor arrives and checks in via kiosk
    // 4. Host receives notification
    // 5. Visitor checks out
    // 6. Visit record is complete
  });

  test('Walk-in visitor journey', async () => {
    // 1. Walk-in visitor arrives at kiosk
    // 2. Fills out information
    // 3. Selects host from directory
    // 4. Host approves/denies visit
    // 5. Badge printed if approved
  });
});
```

#### 2. Security Testing
**Status**: ❌ **Not Implemented**  
**Priority**: Critical

```typescript
// Needed: Security-focused tests
describe('Security Tests', () => {
  test('should prevent unauthorized access to tenant data', async () => {
    // Test cross-tenant data access prevention
  });

  test('should validate JWT tokens properly', async () => {
    // Test token validation, expiry, manipulation
  });

  test('should prevent SQL injection', async () => {
    // Test various injection patterns
  });

  test('should handle rate limiting correctly', async () => {
    // Test rate limiting enforcement
  });
});
```

#### 3. Performance Testing
**Status**: ❌ **Not Implemented**  
**Priority**: Medium

```csharp
// Needed: Performance and load tests
[TestFixture]
public class PerformanceTests
{
    [Test]
    public async Task CheckIn_Under_Load_Should_Maintain_Performance()
    {
        // Load test: 1000 concurrent check-ins
        var tasks = new List<Task>();
        for (int i = 0; i < 1000; i++)
        {
            tasks.Add(SimulateCheckInAsync());
        }
        
        var stopwatch = Stopwatch.StartNew();
        await Task.WhenAll(tasks);
        stopwatch.Stop();
        
        // Assert: Average response time < 2 seconds
        var avgTime = stopwatch.ElapsedMilliseconds / 1000.0;
        avgTime.Should().BeLessThan(2000);
    }
}
```

#### 4. Integration Testing with External Services
**Status**: 🟡 **Partial Implementation**  
**Priority**: Medium

```csharp
// Needed: External service integration tests
[TestFixture]
public class ExternalIntegrationTests
{
    [Test]
    public async Task EmailService_Should_Send_Notifications()
    {
        // Test actual SMTP integration (test environment)
    }

    [Test]
    public async Task QrCodeService_Should_Generate_Valid_Codes()
    {
        // Test QR code generation and validation
    }

    [Test]
    public async Task FileStorage_Should_Handle_Uploads()
    {
        // Test file upload to configured storage
    }
}
```

## Test Implementation Plan

### Phase 1: Complete Core Coverage (4 weeks)

#### Week 1-2: Backend Tests
- [ ] Complete unit test coverage for Domain entities
- [ ] Add missing service layer tests
- [ ] Implement repository pattern tests
- [ ] Add validation and business rule tests

#### Week 3-4: Frontend Tests
- [ ] Component test coverage for all major components
- [ ] Hook testing for custom React hooks
- [ ] State management tests (Zustand stores)
- [ ] API integration tests (mocked)

### Phase 2: Integration & E2E Tests (3 weeks)

#### Week 5-6: Integration Tests
- [ ] Complete API controller integration tests
- [ ] Database integration tests with real database
- [ ] External service integration tests
- [ ] Multi-tenant data isolation tests

#### Week 7: End-to-End Tests
- [ ] Complete visitor workflow tests
- [ ] Admin workflow tests
- [ ] Error handling and edge case tests
- [ ] Cross-browser compatibility tests

### Phase 3: Specialized Testing (2 weeks)

#### Week 8: Security & Performance
- [ ] Security penetration testing
- [ ] Performance and load testing
- [ ] Accessibility testing (WCAG 2.1)
- [ ] Mobile responsiveness testing

#### Week 9: Test Infrastructure
- [ ] CI/CD test pipeline optimization
- [ ] Test data management and cleanup
- [ ] Test reporting and metrics dashboard
- [ ] Automated test maintenance

## Testing Tools and Frameworks

### Backend Testing Stack

| Tool | Purpose | Status |
|------|---------|--------|
| **xUnit** | Unit testing framework | ✅ Implemented |
| **FluentAssertions** | Assertion library | ✅ Implemented |
| **Moq** | Mocking framework | ✅ Implemented |
| **TestContainers** | Integration testing | 🟡 Partial |
| **WebApplicationFactory** | API testing | ✅ Implemented |
| **Bogus** | Test data generation | ❌ Needed |
| **NBomber** | Load testing | ❌ Needed |

### Frontend Testing Stack

| Tool | Purpose | Status |
|------|---------|--------|
| **Vitest** | Test runner | ✅ Implemented |
| **Testing Library** | Component testing | ✅ Implemented |
| **MSW** | API mocking | 🟡 Partial |
| **Playwright** | E2E testing | ❌ Needed |
| **Storybook** | Component development | ❌ Needed |
| **Axe** | Accessibility testing | ❌ Needed |

### CI/CD Testing Pipeline

```yaml
# GitHub Actions testing workflow
name: Test Pipeline

on: [push, pull_request]

jobs:
  unit-tests:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      - name: Setup .NET
        uses: actions/setup-dotnet@v3
        with:
          dotnet-version: '8.0.x'
      
      - name: Run Unit Tests
        run: |
          dotnet test tests/VMS.UnitTests/ \
            --configuration Release \
            --logger trx \
            --collect:"XPlat Code Coverage" \
            --results-directory ./TestResults

      - name: Generate Coverage Report
        run: |
          dotnet tool install -g dotnet-reportgenerator-globaltool
          reportgenerator \
            -reports:./TestResults/*/coverage.cobertura.xml \
            -targetdir:./CoverageReport \
            -reporttypes:Html

  integration-tests:
    runs-on: ubuntu-latest
    services:
      postgres:
        image: postgres:16
        env:
          POSTGRES_PASSWORD: postgres
        options: >-
          --health-cmd pg_isready
          --health-interval 10s
          --health-timeout 5s
          --health-retries 5
      
    steps:
      - uses: actions/checkout@v4
      - name: Run Integration Tests
        run: dotnet test tests/VMS.IntegrationTests/
        env:
          ConnectionStrings__DefaultConnection: "Host=localhost;Database=vms_test;Username=postgres;Password=postgres"

  e2e-tests:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      - name: Setup Node.js
        uses: actions/setup-node@v3
        with:
          node-version: '18'
      
      - name: Install Playwright
        run: npx playwright install --with-deps
      
      - name: Run E2E Tests
        run: npx playwright test
        env:
          BASE_URL: http://localhost:5173
```

## Quality Gates and Metrics

### Coverage Requirements

| Test Type | Minimum Coverage | Current Status |
|-----------|------------------|----------------|
| **Unit Tests** | 80% | 🟡 75% |
| **Integration Tests** | 60% | 🟡 45% |
| **E2E Tests** | 90% of critical paths | ❌ 0% |
| **Security Tests** | 100% of auth flows | ❌ 0% |

### Test Quality Metrics

```typescript
// Test quality dashboard metrics
interface TestMetrics {
  totalTests: number;
  passRate: number;
  coverage: {
    lines: number;
    branches: number;
    functions: number;
  };
  performance: {
    avgExecutionTime: number;
    slowestTests: TestCase[];
  };
  reliability: {
    flakyTests: TestCase[];
    consecutivePasses: number;
  };
}
```

### Automated Quality Checks

1. **Pre-commit Hooks**
   ```bash
   # Run quick tests before commit
   npm run test:changed
   dotnet test --filter Category=Unit
   ```

2. **Pull Request Checks**
   - All tests must pass
   - Coverage must not decrease by >2%
   - No new security vulnerabilities
   - Performance regression checks

3. **Release Checks**
   - Full test suite execution
   - Security scan completion
   - Load test validation
   - Smoke test in staging environment

---

**Next**: [Known Issues](known-issues.md) | **Previous**: [Configuration](configuration.md)