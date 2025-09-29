using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace LR5
{
    class TextEditorInterpreter
    {
        private Expression expression;

        public TextEditorInterpreter(Expression expression)
        {
            this.expression = expression;
        }

        public void SetExpression(Expression expression)
        {
            this.expression = expression;
        }

        public string InterpretText(string text)
        {
            return expression.Interpret(text);
        }
    }
}
