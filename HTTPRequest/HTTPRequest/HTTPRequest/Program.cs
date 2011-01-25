using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Collections;

namespace HTTPRequest
{
    class Program
    {
        static Hashtable Params;

        static void Main(string[] args)
        {
            ReadArgs(args);            
            
            try
            {
                string Method = (string)Params["method"];
                string URL = (string)Params["url"];
                int TimeOut = 10000;
                int.TryParse((string)Params["timeout"], out TimeOut);

                Console.WriteLine(string.Format("Starting {0} {1}", Method, URL));
                Request(Method, URL, TimeOut);
                Console.WriteLine("Complete");
            }
            catch (Exception e)
            {
                Console.WriteLine(string.Format("Error/r/n{0}", e.Message));
            }
        }

        static void Request(string Method, string URL, int TimeOut)
        {
            HttpWebRequest Request = (HttpWebRequest)WebRequest.Create(URL);
            Request.Method = Method;
            Request.Proxy.Credentials = System.Net.CredentialCache.DefaultCredentials;
            Request.Timeout = TimeOut;            
            Request.GetResponse();
        }

        static void ReadArgs(string[] args)
        {
            Params = new Hashtable();

            for (int i = 0; i < args.Length; i++)
            {
                if (args[i].Contains('='))
                {
                    string[] temp = args[i].Split('=');
                    
                    string first = temp[0].Substring(0, 1);

                    if ((first == "/" || first == "-") && temp[0].Length > 1)
                        temp[0] = temp[0].Substring(1, temp[0].Length - 1);

                    if (temp.Length > 2)    //if there were more than one = (in the value), reassemble
                    {
                        for (int n = 2; n < temp.Length; n++)
                            temp[1] += "=" + temp[n];
                    }

                    Params.Add(temp[0].ToLower(), temp[1]);                    
                }
            }
        }
    }    

}
