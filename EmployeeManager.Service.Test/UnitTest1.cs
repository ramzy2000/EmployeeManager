namespace EmployeeManager.Service.Test;

using EmployeeManager.Service.Models;

public class UnitTest1
{
    [Fact]
    public void Test1()
    {
	    Employee employee = new Employee {Name="Casey"};
	    Assert.Equal(employee.Name, "Casey");
    }
}
