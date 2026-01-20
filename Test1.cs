using Microsoft.VisualStudio.TestTools.UnitTesting;
using StudentManagement;
using System;
//this test class will cover various scenarios for the StudentResultCalculator class including valid inputs, boundary conditions, and invalid inputs.
namespace StudentManagement.Tests
{
    [TestClass]// Marks this class as containing unit tests
    public class StudentResultCalculatorTests
    {
        private StudentResultCalculator calculator;

        [TestInitialize]// This method runs before each test
        public void Setup()
        {
            calculator = new StudentResultCalculator();
        }

        // 1. Calculate total marks for 3 valid subjects
        [TestMethod]// Marks this method as a unit test
        public void CalculateTotal_ValidMarks_ReturnsCorrectTotal()
        {//AAA Pattern: Arrange, Act, Assert
            int result = calculator.CalculateTotal(70, 80, 90);// Arrange & Act
            Assert.AreEqual(240, result);// Assert
        }

        // 2. Return zero when all marks are zero
        [TestMethod]
        public void CalculateTotal_AllZeroMarks_ReturnsZero()
        {
            int result = calculator.CalculateTotal(0, 0, 0);
            Assert.AreEqual(0, result);
        }

        // 3. Calculate average marks correctly
        [TestMethod]
        public void CalculateAverage_ValidMarks_ReturnsCorrectAverage()
        {
            double result = calculator.CalculateAverage(60, 70, 80);
            Assert.AreEqual(70, result);
        }

        // 4. Return grade A when average ≥ 80
        [TestMethod]
        public void CalculateGrade_AverageAbove80_ReturnsGradeA()
        {
            string grade = calculator.CalculateGrade(85, 80, 90);
            Assert.AreEqual("A", grade);
        }

        // 5. Return grade B when average between 60–79
        [TestMethod]
        public void CalculateGrade_AverageBetween60And79_ReturnsGradeB()
        {
            string grade = calculator.CalculateGrade(65, 70, 75);
            Assert.AreEqual("B", grade);
        }

        // 6. Return grade C when average between 40–59
        [TestMethod]
        public void CalculateGrade_AverageBetween40And59_ReturnsGradeC()
        {
            string grade = calculator.CalculateGrade(45, 50, 55);
            Assert.AreEqual("C", grade);
        }

        // 7. Return Fail when average < 40
        [TestMethod]
        public void CalculateGrade_AverageBelow40_ReturnsFail()
        {
            string grade = calculator.CalculateGrade(30, 35, 25);
            Assert.AreEqual("Fail", grade);
        }

        // 8. Should not allow negative marks
        [TestMethod]
        //try catch here is used to verify that an exception is thrown for invalid input and the test will pass if the exception is caught.
        public void CalculateTotal_NegativeMarks_ThrowsException()
        {
            try
            {
                calculator.CalculateTotal(-10, 50, 60);
                Assert.Fail("Exception was expected but not thrown");
            }
            catch (ArgumentException)
            {
                Assert.IsTrue(true);
            }
        }

        // 9. Should not allow marks greater than 100
        [TestMethod]
        public void CalculateTotal_MarksGreaterThan100_ThrowsException()
        {
            try
            {
                calculator.CalculateTotal(110, 90, 80);
                Assert.Fail("Exception was expected but not thrown");
            }
            catch (ArgumentException)
            {
                Assert.IsTrue(true);
            }
        }

        // 10. Throw exception for invalid input
        [TestMethod]
        public void CalculateAverage_InvalidInput_ThrowsException()
        {
            try
            {
                calculator.CalculateAverage(50, -5, 30);
                Assert.Fail("Exception was expected but not thrown");
            }
            catch (ArgumentException)
            {
                Assert.IsTrue(true);
            }
        }
    }
}
/*Unit testing
 It is a software testing technique where individual units or components of a software application are tested in isolation to ensure they function correctly.
The primary goal of unit testing is to validate that each unit of the software performs as expected,
helping to identify and fix bugs early in the development process.
In this program, we have created a test class StudentResultCalculatorTests that contains multiple test methods to verify the functionality of the StudentResultCalculator class.
the tests cover various scenarios including valid inputs, boundary conditions, and invalid inputs to ensure the robustness of the StudentResultCalculator class.
we have used the AAA (Arrange, Act, Assert) pattern to structure our tests for clarity and maintainability.
then we have used try-catch blocks to verify that exceptions are thrown for invalid inputs, ensuring that the validation logic in the StudentResultCalculator class works as intended.
Each test method is decorated with the [TestMethod] attribute to indicate that it is a unit test.
 */