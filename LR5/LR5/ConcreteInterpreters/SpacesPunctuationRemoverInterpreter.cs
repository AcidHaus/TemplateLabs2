using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace LR5
{
    class RemoveExtraSpacesBeforePunctuationExpression : Expression
    {
        public override string Interpret(string text)
        {
            string result = text.Replace(" (", "(")
                                .Replace(" )", ")")
                                .Replace(" ,", ",")
                                .Replace(" .", ".");
            return result;
        }
    }
}
