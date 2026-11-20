using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using MyFileStorage;
    internal class clsGlobal
    {
             public static clsUsers _CurrentUser;
             private static string _UserName;
             private static string _Password;

              public static string UserName
    {
        get { return _UserName; }
    }
              public static string Password { get { return _Password; } }

          private static string TxtPath= Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Login.txt");


          public static  bool SaveLoginInfoForRememberMy()
          {
                string line=_CurrentUser.UserName.Trim()+"|"+_CurrentUser.Password.Trim();
                return  FileStorage.AddLineToTextFile(TxtPath, line);
          }
        
        public static bool ClearLoginInfoFileForRememberMy()
      {
        return FileStorage.DeleteFile(TxtPath);
      }
           public static bool LoadLoginInfoForRememberMy()
          {
              List<string> loginInfo= FileStorage.ReadAllLines(TxtPath);
               if(loginInfo.Count==0)
               return false;

                string[] Field= loginInfo[0].Split('|');
               if (Field.Length != 0)
                  {
                    _UserName = Field[0];
                    _Password = Field[1];
                     return true;
                } 
                 return false;
              
           }
    }

