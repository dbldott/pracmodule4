namespace Documents
{
    public class Invoice : Document
    {
        public override void Open()
        {
            Console.WriteLine("Opening Invoice document...");
        }
    }
}