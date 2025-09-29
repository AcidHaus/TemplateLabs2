using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace LR5
{
    class RemoveExtraSpacesInterpreter : Expression
    {
        public override string Interpret(string text)
        {
            return string.Join(" ", text.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
        }
    }
}
