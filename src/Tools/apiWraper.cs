using System;
using System.Threading.Tasks;

namespace engine;
public class ApiWraper
{
    public static string ApiSelector(string tier)
    {
        
        string result = tier switch
        {
            "free" => "Total Virus",
            "paid" => "Security Trails",
            _ => "total virus",
        };

        return result;
    }
}