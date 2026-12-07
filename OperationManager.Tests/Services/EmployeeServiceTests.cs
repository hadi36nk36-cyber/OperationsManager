using AutoMapper;
using Moq;
using Xunit;
using OperationsManager.Api.Application.DTOs.Employee;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Application.Services;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Enums;
using OperationsManager.Api.Domain.Exceptions;
using OperationsManager.Api.Domain.ValueObjects;

namespace OperationsManager.Tests.Services;

public class EmployeeServiceTests
{
    private readonly Mock<IEmployeeRepository> _employeeRepo;
    private readonly Mock<IMapper> _mapper;
    private readonly EmployeeService _service;

    public EmployeeServiceTests()
    {
        _employeeRepo = new Mock<IEmployeeRepository>();
        _mapper = new Mock<IMapper>();

        _service = new EmployeeService(_employeeRepo.Object, _mapper.Object);
    }

    private EmployeeDto GetValidDto()
    {
        return new EmployeeDto
        {
            PersonnelCode = "EMP001",
            NationalCode = GetValidNationalCode(),
            FirstName = "Ali",
            LastName = "Ahmadi",
            PhoneNumber = "09120000000",
            HireDate = new DateOnly(2025, 1, 1),
            EmploymentType = (int)Enum.GetValues<EmploymentType>()[0],
            LeaveBalance = 10,
            DepartmentId = 1,
            PositionId = 1
        };
    }

    private string GetValidNationalCode()
    {
        var value = "123456789";
        int[] coefficients = { 10, 9, 8, 7, 6, 5, 4, 3, 2 };

        int sum = 0;

        for (int i = 0; i < 9; i++)
            sum += (value[i] - '0') * coefficients[i];

        int remainder = sum % 11;
        int controlDigit = remainder < 2 ? remainder : 11 - remainder;

        return value + controlDigit;
    }

    private void SetupValidations()
    {
        _employeeRepo.Setup(r => r.IsPersonnelCodeDuplicateAsync(It.IsAny<string>(), It.IsAny<int?>())).ReturnsAsync(false);
        _employeeRepo.Setup(r => r.IsNationalCodeDuplicateAsync(It.IsAny<NationalCode>(), It.IsAny<int?>())).ReturnsAsync(false);
        _employeeRepo.Setup(r => r.IsDepartmentActiveAsync(It.IsAny<int>())).ReturnsAsync(true);
        _employeeRepo.Setup(r => r.IsPositionActiveAsync(It.IsAny<int>())).ReturnsAsync(true);
    }

    [Fact]
    public async Task CreateAsync_WithValidData_ShouldCreateEmployee()
    {
        var dto = GetValidDto();

        SetupValidations();

        _employeeRepo.Setup(r => r.AddAsync(It.IsAny<Employee>()))
            .Callback<Employee>(e => e.Id = 10)
            .Returns(Task.CompletedTask);

        var result = await _service.CreateAsync(dto);

        Assert.Equal(10, result);

        _employeeRepo.Verify(r => r.AddAsync(It.Is<Employee>(e =>
            e.PersonnelCode == dto.PersonnelCode &&
            e.DepartmentId == dto.DepartmentId &&
            e.PositionId == dto.PositionId &&
            e.IsActive)), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WithInvalidNationalCode_ShouldThrowBusinessException()
    {
        var dto = GetValidDto();
        dto.NationalCode = "1234567890";

        await Assert.ThrowsAsync<BusinessException>(() => _service.CreateAsync(dto));

        _employeeRepo.Verify(r => r.AddAsync(It.IsAny<Employee>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_WithDuplicatePersonnelCode_ShouldThrowDuplicateException()
    {
        var dto = GetValidDto();

        _employeeRepo.Setup(r => r.IsPersonnelCodeDuplicateAsync(dto.PersonnelCode, null))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<DuplicateException>(() => _service.CreateAsync(dto));

        _employeeRepo.Verify(r => r.AddAsync(It.IsAny<Employee>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_WithDuplicateNationalCode_ShouldThrowDuplicateException()
    {
        var dto = GetValidDto();

        _employeeRepo.Setup(r => r.IsPersonnelCodeDuplicateAsync(It.IsAny<string>(), It.IsAny<int?>()))
            .ReturnsAsync(false);

        _employeeRepo.Setup(r => r.IsNationalCodeDuplicateAsync(It.IsAny<NationalCode>(), It.IsAny<int?>()))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<DuplicateException>(() => _service.CreateAsync(dto));

        _employeeRepo.Verify(r => r.AddAsync(It.IsAny<Employee>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_WithInactiveDepartment_ShouldThrowBusinessException()
    {
        var dto = GetValidDto();

        _employeeRepo.Setup(r => r.IsPersonnelCodeDuplicateAsync(It.IsAny<string>(), It.IsAny<int?>())).ReturnsAsync(false);
        _employeeRepo.Setup(r => r.IsNationalCodeDuplicateAsync(It.IsAny<NationalCode>(), It.IsAny<int?>())).ReturnsAsync(false);
        _employeeRepo.Setup(r => r.IsDepartmentActiveAsync(dto.DepartmentId)).ReturnsAsync(false);

        await Assert.ThrowsAsync<BusinessException>(() => _service.CreateAsync(dto));

        _employeeRepo.Verify(r => r.AddAsync(It.IsAny<Employee>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_WithInactivePosition_ShouldThrowBusinessException()
    {
        var dto = GetValidDto();

        _employeeRepo.Setup(r => r.IsPersonnelCodeDuplicateAsync(It.IsAny<string>(), It.IsAny<int?>())).ReturnsAsync(false);
        _employeeRepo.Setup(r => r.IsNationalCodeDuplicateAsync(It.IsAny<NationalCode>(), It.IsAny<int?>())).ReturnsAsync(false);
        _employeeRepo.Setup(r => r.IsDepartmentActiveAsync(dto.DepartmentId)).ReturnsAsync(true);
        _employeeRepo.Setup(r => r.IsPositionActiveAsync(dto.PositionId)).ReturnsAsync(false);

        await Assert.ThrowsAsync<BusinessException>(() => _service.CreateAsync(dto));

        _employeeRepo.Verify(r => r.AddAsync(It.IsAny<Employee>()), Times.Never);
    }
}