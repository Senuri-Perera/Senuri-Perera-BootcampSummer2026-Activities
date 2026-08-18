using CSharp.Activity.Delegates;

namespace LoanProcessing
{
    internal class Program
    {
        static void Show(LoanApplicant applicant)
        {
            Console.WriteLine($"Credit Score: {applicant.CreditScore}");
        }

        static void Main(string[] args)
        {
            LoanSystem loanSystem = new LoanSystem();

            loanSystem.ProcessLoanApplication(Show);

            Console.WriteLine("Press ENTER to exit...");
            Console.ReadLine();
        }
    }
}