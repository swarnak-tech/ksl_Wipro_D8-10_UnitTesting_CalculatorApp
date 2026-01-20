using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTesting_CalculatorApp
{
    //step1: Creating a .NET Application that needs to be tested
    //step2: Creating a Unit Test Project to test the .NETApplication - another Project in same solution and connnect it to main project vi reference
    //step3: Writing Unit Test cases in the Unit Test Project to test the .NET Application
    //step4: Understand the Project structure
    //step5: Create a test claass and write test methods
    //step6: write test method using  AAA pattern(Arrange, Act, Assert)
    //step7: Add Multipletest cases 
    //step8: Run the tests using Test Explorer window
    public class Clalculator//this class represents the unit under test(UUT)
    {
        //here will define few methods for calculator app
        public int Add(int a, int b)
        {
            return a + b;
        }
        public int Subtract(int a, int b)
        {
            return a - b;
        }
        public int Multiply(int a, int b)
        {
            return a * b;
        }
        public int Divide(int a, int b)
        {
            if (b == 0)
            {
                throw new DivideByZeroException("Denominator cannot be zero.");
            }
            return a / b;
        }
        public int Modulus(int a, int b)
        {
            return a % b;
        }
        
    }
}
