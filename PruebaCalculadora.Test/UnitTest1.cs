using PruebaCalculadora;

namespace PruebaCalculadora.Test
{
    public class Tests
    {
        private ExpressionParser _parser;

        [SetUp]
        public void Setup()
        {
            _parser = new ExpressionParser();
        }

        [TestCase("5 6 * 3 2 * 3 * -", 12)]
        [TestCase("16 ~", -17)]
        [TestCase("2 4 *", 8)]
        [TestCase("10 3 /", 3)]
        [TestCase("4 3 %", 1)]
        [TestCase("7 3 +", 10)]
        [TestCase("45 3 -", 42)]
        [TestCase("17 4 &", 0)]
        [TestCase("5 3 |", 7)]
        [TestCase("511 56 ^", 455)]
        [TestCase("42 21 |", 63)]
        public void Parse_ExpresionesValidas_RetornaResultadoCorrecto(string expresion, int esperado)
        {
            int resultado = _parser.Parse(expresion);
            Assert.That(resultado, Is.EqualTo(esperado));
        }
    }
}