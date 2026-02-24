using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using PowerCalc;

namespace PowerCalcAndTest
{
    [TestClass]
    public class PowerCalculatorTests
    {

        [TestMethod]
        public void TestPositiveExponent()
        {
            //Leírás: Teszteli, hogy a pozitív kitevővel rendelkező szám helyes eredményt ad - e, például 2 ^ 3 = 8.

            int alap = 2;
            int hatvany = 3;
            var PowerCalculat = new PowerCalculator();
            int result = PowerCalculat.CalculatePower(alap, hatvany);

            Assert.AreEqual(result, 8);
        }

        [TestMethod] 
        public void TestZeroExponent()
        {
            //Leírás: Teszteli, hogy a pozitív kitevővel rendelkező szám helyes eredményt ad - e, például 2 ^ 3 = 8.

            int alap = 5;
            int hatvany = 0;
            var PowerCalculat = new PowerCalculator();
            int result = PowerCalculat.CalculatePower(alap, hatvany);

            Assert.AreEqual(result, 0);
        }

        [TestMethod] 
        public void TestNegativeExponent()
        {
            //Leírás: Teszteli, hogy a pozitív kitevővel rendelkező szám helyes eredményt ad - e, például 2 ^ 3 = 8.

            int alap = 2;
            int hatvany = -2;
            var PowerCalculat = new PowerCalculator();
            double result = PowerCalculat.CalculatePower(alap, hatvany);

            Assert.AreEqual(result, 0.25);
        }

        

        [TestMethod]
        public void TestZeroBasePositiveExponent()
        {
            //Leírás: Teszteli, hogy a pozitív kitevővel rendelkező szám helyes eredményt ad - e, például 2 ^ 3 = 8.

            int alap = 0;
            int hatvany = 5;
            var PowerCalculat = new PowerCalculator();
            double result = PowerCalculat.CalculatePower(alap, hatvany);

            Assert.AreEqual(result, 0);
        }

        [TestMethod]
        public void TestZeroBaseZeroExponent()
        {
            //Leírás: Teszteli, hogy a pozitív kitevővel rendelkező szám helyes eredményt ad - e, például 2 ^ 3 = 8.

            int alap = 0;
            int hatvany = 0;
            var PowerCalculat = new PowerCalculator();
            double result = PowerCalculat.CalculatePower(alap, hatvany);

            Assert.AreEqual(result, 1);
        }

        [TestMethod]
        public void TestOneBaseAnyExponent()
        {
            //Leírás: Teszteli, hogy a pozitív kitevővel rendelkező szám helyes eredményt ad - e, például 2 ^ 3 = 8.

            int alap = 1;
            int hatvany = 100;
            var PowerCalculat = new PowerCalculator();
            double result = PowerCalculat.CalculatePower(alap, hatvany);

            Assert.AreEqual(result, 1);
        }

        [TestMethod]
        public void TestNegativeBaseEvenExponent()
        {
            //Leírás: Teszteli, hogy a pozitív kitevővel rendelkező szám helyes eredményt ad - e, például 2 ^ 3 = 8.

            int alap = -3;
            int hatvany = 4;
            var PowerCalculat = new PowerCalculator();
            double result = PowerCalculat.CalculatePower(alap, hatvany);

            Assert.AreEqual(result, 81);
        }

        [TestMethod]
        public void TestNegativeBaseOddExponent()
        {
            //Leírás: Teszteli, hogy a pozitív kitevővel rendelkező szám helyes eredményt ad - e, például 2 ^ 3 = 8.

            int alap = -2;
            int hatvany = 3;
            var PowerCalculat = new PowerCalculator();
            double result = PowerCalculat.CalculatePower(alap, hatvany);

            Assert.AreEqual(result, -8);
        }

        [TestMethod]
        public void TestNegativeBaseNegativeExponent()
        {
            //Leírás: Teszteli, hogy a pozitív kitevővel rendelkező szám helyes eredményt ad - e, például 2 ^ 3 = 8.

            int alap = -2;
            int hatvany = -2;
            var PowerCalculat = new PowerCalculator();
            double result = PowerCalculat.CalculatePower(alap, hatvany);

            Assert.AreEqual(result, 0.25);
        }

    }

    
}
