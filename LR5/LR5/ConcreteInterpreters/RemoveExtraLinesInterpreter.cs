using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace LR5
{
    class RemoveExtraNewLinesExpression : Expression
    {
        public override string Interpret(string text)
        {
            StringBuilder sb = new StringBuilder();
            string[] lines = text.Split('\n');

            foreach (string line in lines)
            {
                if (!string.IsNullOrWhiteSpace(line))
                {
                    sb.AppendLine(line);
                }
            }

            return sb.ToString();
        }
    }
}
