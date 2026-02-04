using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaCalculadora
{
    /// <summary>
    /// Parser de expresiones en Notación Polaca Inversa (RPN).
    /// Evalúa expresiones enteras usando una pila (stack).
    /// </summary>
    public class ExpressionParser
    {
        #region Operadores
        // Operadores binarios: requieren dos operandos (op1 operador op2)
        private readonly Dictionary<string, Func<int, int, int>> _binOperators;
        // Operadores unitatios: rwquiere un solo operador (op1)
        private readonly Dictionary<string, Func<int, int>> _unitOperators;

        public ExpressionParser()
        {
            _binOperators = new Dictionary<string, Func<int, int, int>>
            {
                {"+", (a, b) => a + b },
                {"-", (a, b) => a - b },
                {"*", (a, b) => a * b },
                {"/", (a, b) => a / b },
                {"%", (a, b) => a % b },
                {"&", (a, b) => a & b },
                {"^", (a, b) => a ^ b },
                {"|", (a, b) => a | b }
            };

            _unitOperators = new Dictionary<string, Func<int, int>>
            {
                {"~", a => ~a }
            };
        }

        #endregion

        #region Parser
        /// <summary>
        /// Evalua una expresión en notación polaca inversa (RPN).
        /// Recorre los tokens de izquierda a derecha utilizando un stack.
        /// </summary>
        /// <param name="expresion">Expresión RPN separada por espacios</param>
        /// <returns>Resultado entreo de la evaluación</returns>
        public int Parse(string expresion)
        {
            if (string.IsNullOrWhiteSpace(expresion))
                throw new ArgumentException("La expresión no puede estar vacía");

            Stack<int> stack = new Stack<int>();
            string[] tokens = expresion.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            foreach (string token in tokens)
            {
                if (_binOperators.ContainsKey(token))
                {
                    int op2 = stack.Pop();
                    int op1 = stack.Pop();

                    int result = _binOperators[token](op1, op2);
                    stack.Push(result);
                } 
                else if (_unitOperators.ContainsKey(token))
                {
                    int op = stack.Pop();

                    int resultado = _unitOperators[token](op);
                    stack.Push(resultado);
                }
                else
                {
                    stack.Push(int.Parse(token.ToString()));
                }
            }

            if (stack.Count != 1)
                throw new InvalidOperationException("Expresión RPN inválida.");

            return stack.Pop();
        }
        #endregion
    }
}
