namespace LR5
{
    class Program
    {
        static void Main()
        {
            string text = "Some   text - with  multiple  errors. \n\n\"Quoted\" text.";

            TextEditorInterpreter interpreter = new TextEditorInterpreter(new RemoveExtraSpacesInterpreter());
            Console.WriteLine(interpreter.InterpretText(text));

            interpreter.SetExpression(new ReplaceHyphenInterpreter());
            Console.WriteLine(interpreter.InterpretText(text));

            interpreter.SetExpression(new ReplaceQuotesExpression());
            Console.WriteLine(interpreter.InterpretText(text));

            interpreter.SetExpression(new RemoveExtraSpacesBeforePunctuationExpression());
            Console.WriteLine(interpreter.InterpretText(text));

            interpreter.SetExpression(new RemoveExtraNewLinesExpression());
            Console.WriteLine(interpreter.InterpretText(text));

            interpreter.SetExpression(new RemoveDotsInterpreter());
            Console.WriteLine(interpreter.InterpretText(text));
        }
    }
}