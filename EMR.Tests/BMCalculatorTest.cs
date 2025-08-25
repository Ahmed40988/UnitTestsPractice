namespace EMR.Tests
{
    public class BMCalculatorTest
    {
        [Fact]
        public void CalculateBMi_whenHeightAndWeightAreGreaterThanZero_ShoudCalculateBMICorrectly()
        {
            //Arrange
            var sut=new BMCalculator();

            //ACT
            var result = sut.CalculateBMi(1.72, 83);
            //Assert
            Assert.Equal(28.055705786911847, result );
        }
        [Fact]
        public void CalculateBMi_whenHeightAndWeightAreZero_ShoudCalculateBMIreturnZero()
        {
            //Arrange
            var sut=new BMCalculator();

            //ACT
            var result = sut.CalculateBMi(0, 0);
            //Assert
            Assert.Equal(0, result );
        }

        [Fact]
        public void CalculateBMi_whenHeightisZeroAndWeightIsNotZero_ShoudCalculateBMIreturnZero()
        {
            //Arrange
            var sut=new BMCalculator();

            //ACT
            var result = sut.CalculateBMi(0, 84);
            //Assert
            Assert.Equal(0, result );
        }
        
        [Fact]
        public void CalculateBMi_whenHeightIsNotZeroAndWeightIsZero_ShoudCalculateBMIreturnZero()
        {
            //Arrange
            var sut=new BMCalculator();

            //ACT
            var result = sut.CalculateBMi(172,0);
            //Assert
            Assert.Equal(0, result );
        }
    }
}