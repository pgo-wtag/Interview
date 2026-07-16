public class Worker 
{
    public string Name; 

    public void PerformDuty(string role) 
    {
        if (role == "DEVELOPER") 
        {
            Console.WriteLine("Writing code...");
        } 
        else if (role == "MANAGER") 
        {
            Console.WriteLine("Scheduling meetings...");
        }
    }
}