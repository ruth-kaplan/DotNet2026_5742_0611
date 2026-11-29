namespace DalList;
using DalFacade.DalApi;
using DalTest;


internal class Program
{
    private static readonly IDal s_dal = new DalList();



    static void Main(string[] args)
    {
        try
        {
            Initialization.Initialize(s_dal);
        }
        catch Exception ex()
        { 
        
        }
    }
}



