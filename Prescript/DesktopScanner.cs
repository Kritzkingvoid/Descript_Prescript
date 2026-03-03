//using Microsoft.VisualBasic.FileIO;
//using System;
//using System.Collections.Generic;
//using System.IO;
//using SearchOption = System.IO.SearchOption;

//namespace Prescript
//{
//    public class DesktopScanner
//    {
//        //⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⡿⠿⠛⣛⣛⣛⣛⡛⠛⠻⠿⢿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿
//        //⣿⣿⣿⣿⣿⣿⣿⣿⠿⠋⢀⣴⣿⠿⠛⠛⠛⠿⣿⠶⠀⠀⠠⣈⡉⠙⠛⠿⣿⣿⣿⣿⣿⣿⣿⣿
//        //⣿⣿⣿⣿⣿⠟⠋⣁⠐⠚⠛⢛⠁⠀⠲⣶⠤⠀⠠⠀⠲⣦⠀⠀⠙⠛⠂⠀⠀⠙⢿⣿⣿⣿⣿⣿
//        //⣿⣿⠟⠛⠁⠠⠚⠛⠀⠿⠖⠈⠉⢉⣀⣤⣤⣶⣶⣦⣄⡈⠁⠘⠦⡈⠃⡀⢨⣷⣄⠈⠻⣿⣿⣿
//        //⣿⡇⢠⣷⡀⠀⠀⢉⣀⣴⣶⣾⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣶⣦⣄⣀⠀⠀⠉⠉⠳⡄⠉⠉⢻
//        //⣿⡇⠘⠟⠁⣰⣾⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣷⣄⠀⠀⠀⢀⡠⣧⠀
//        //⣿⡿⠀⠀⠘⢻⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣦⡀⠀⠉⠻⡿⠀
//        //⣿⠃⠠⠀⠆⠀⠿⣿⡇⠉⠻⣿⣿⣿⣿⣿⣿⠛⠛⠿⢿⣿⣿⣿⡟⠉⠛⠿⠿⣟⠁⠀⠒⠀⠀⣴
//        //⣿⠀⠀⠀⣀⡀⢠⣀⢁⣷⣤⡀⠉⠻⠿⣿⡿⠀⢲⣤⣀⠀⠙⠛⠷⠀⢳⣦⣄⡀⠀⠀⠀⠀⠀⢸
//        //⣿⠀⢀⣿⣿⡇⠚⠛⠛⠛⠛⠛⠓⠂⢠⣈⣀⣀⠀⠛⣿⣿⡟⠒⠒⠒⠚⠛⠿⢿⡇⣤⣷⡄⢻⣿
//        //⣿⠀⣿⣿⣿⡇⣿⡇⠘⠋⢀⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣇⣘⣁⣠⣶⣾⡇⣿⣿⣧⠘⣿
//        //⡏⠀⣿⣿⣿⡇⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⠁⣿⣿⣿⠀⣿
//        //⣷⠀⠀⣿⣿⣇⠈⠻⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⠏⢠⡿⢿⣿⠀⣿
//        //⣿⣷⣦⠀⠉⠀⠀⠄⠈⠛⠿⣿⣿⣿⣿⣿⠿⢿⣿⣿⣿⣿⣿⣿⣿⣿⡿⠟⠁⠀⠙⠇⠀⠙⢀⣿
//        //⣿⣿⣿⠀⠳⣶⣶⣶⣶⣶⣦⣄⡉⠉⠙⠛⠀⠒⠀⠘⠛⠛⠛⠋⢉⣁⣤⣶⡶⠂⢀⣴⣶⣶⣿⣿
//        //⣿⣿⣿⣷⣤⡄⢹⣿⣿⡿⠛⠁⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠙⢿⣿⣿⣿⡇⠰⠿⠛⢿⣿⣿⣿
//        //⣿⣿⣿⡟⠛⣷⠀⢿⣿⠀⠐⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣿⣿⣿⡿⠦⠀⠀⢸⣿⣿⣿
//        //⣿⣿⣿⣧⣀⠈⠀⠼⠿⠷⠶⠂⠀⠀⠀⣀⣀⣀⣀⠀⠀⠀⠠⠤⢴⣿⡟⠛⢛⠀⣶⣾⣿⣿⣿⣿
//        //⣿⣿⣿⣿⣿⣿⣀⣴⣶⣶⣤⣀⣀⣤⣤⣤⣤⣤⣤⣄⡀⠀⠀⣤⣤⣈⣁⣀⣤⣿⣿⣿⣿⣿⣿⣿

//        //The Function for the file Deletions system
//        //Which I completely remove from the main functions, removing the File deletion to the final exe
//        //Feel free to add it back 

//        //I can't guarantee that this will work for all machines  due to permissions and any additional
//        //security measures that may be in place.
//        private readonly string _desktopPath;
//        private List<string> _storedFiles;
//        public DesktopScanner()
//        {
//            _desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
//            _storedFiles = new List<string>();
//            _storedFiles.Clear();
//        }
//        public void ScanDesktop(bool includeSubdirectories, bool allowDirectories)
//        {
//            _storedFiles.Clear();

//            if (!Directory.Exists(_desktopPath))
//            {
//                return;
//            }

//            SearchOption option;

//            if (includeSubdirectories == true)
//            {
//                option = SearchOption.AllDirectories;
//            }
//            else
//            {
//                option = SearchOption.TopDirectoryOnly;
//            }

//            try
//            {
//                string[] files = Directory.GetFiles(_desktopPath, "*", option);

//                for (int i = 0; i < files.Length; i++)
//                {
//                    FileAttributes attributes = File.GetAttributes(files[i]);

//                    if ((attributes & FileAttributes.Hidden) == FileAttributes.Hidden)
//                    {
//                        continue;
//                    }
//                    if (Path.GetFileName(files[i]) == "Prescript.exe" || Path.GetFileName(files[i]) == "Prescript.exe.lnk")
//                    {
//                        continue;
//                    }
//                    _storedFiles.Add(files[i]);
//                }

//                if (allowDirectories == true)
//                {
//                    string[] directories = Directory.GetDirectories(_desktopPath, "*", option);

//                    for (int i = 0; i < directories.Length; i++)
//                    {
//                        FileAttributes attributes = File.GetAttributes(directories[i]);

//                        if ((attributes & FileAttributes.Hidden) == FileAttributes.Hidden)
//                        {
//                            continue;
//                        }

//                        _storedFiles.Add(directories[i]);
//                    }
//                }
//            }
//            catch (Exception)
//            {
//            }
//        }
//        public string MoveNextFileToRecycleBin()
//        {
//            if (_storedFiles.Count == 0)
//            {
//                return "ERROR";
//            }

//            string path = _storedFiles[0];
//            string name = Path.GetFileNameWithoutExtension(path);

//            try
//            {
//                if (File.Exists(path))
//                {
//                    FileSystem.DeleteFile(
//                        path,
//                        UIOption.OnlyErrorDialogs,
//                        RecycleOption.SendToRecycleBin
//                    );
//                }
//                else
//                {
//                    if (Directory.Exists(path))
//                    {
//                        FileSystem.DeleteDirectory(
//                            path,
//                            UIOption.OnlyErrorDialogs,
//                            RecycleOption.SendToRecycleBin
//                        );
//                    }
//                }

//                _storedFiles.RemoveAt(0);
//            }
//            catch (UnauthorizedAccessException)
//            {
//                _storedFiles.RemoveAt(0);
//            }
//            catch (Exception)
//            {
//                _storedFiles.RemoveAt(0);
//            }

//            return name;
//        }
//    }
//}
