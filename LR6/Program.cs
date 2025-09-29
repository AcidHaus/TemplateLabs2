namespace LR6
{
    class Program
    {
        public static void Main(string[] args)
        {
            Orioks orioks = new Orioks();
            Deanery deanery = new Deanery("Деканат МИЭТ", orioks);

            orioks.PostNewPerfomance("Белобрюхов Сергей Евгеньевич");

            orioks.PostNewPerfomance("ББ ВВ ББ");

            orioks.AcademicPerfomance.PrintPerfomance();

            orioks.PostNewPerfomance("Ввб бб бб");

            orioks.AcademicPerfomance.PrintPerfomance();


            deanery.StopCheckingPerfomance();
         }
    }
}