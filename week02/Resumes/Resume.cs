using System.Diagnostics;

public class Resume
{
    public string _allName = "";
    

    public List<Job>_jobs = new List<Job>();

    public void ShowResume()
    {
        Console.WriteLine($"Name: {_allName}");
        Console.WriteLine($"Jobs:");

        foreach (Job job in _jobs)
       {
        
        job.ShowJobDescription();
       
       }
    }

}