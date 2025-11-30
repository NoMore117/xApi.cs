   public class xApi
   {
       // ms-settings:easeofaccess-otheroptions
       // public const string xSetting
       public static void xRunSetting(string pcmd)
       {
           try
           {
               ProcessStartInfo info = new ProcessStartInfo("cmd.exe", "/c " + pcmd);
               info.CreateNoWindow = true;
               info.UseShellExecute = false;
               Process.Start(info);
           }
           catch (Exception ex)
           {
               System.Windows.Forms.MessageBox.Show("Can't Run this Cmd, Please Check your Link.\n" + ex.ToString());
           }
       }
       public static void xRunCmd(string pcmd)
       {
           try
           {
               ProcessStartInfo info = new ProcessStartInfo("cmd.exe", "/c " + pcmd);
               info.CreateNoWindow = true;
               info.UseShellExecute = false;
               Process.Start(info);
           }
           catch (Exception ex)
           {
               System.Windows.Forms.MessageBox.Show("Can't Run this Cmd, Please Check your Link.\n" + ex.ToString());
           }
       }
       public static void xRunCmd1(string _cmd)
       {
           try
           {
               System.Diagnostics.Process.Start(_cmd);
           }
           catch (Exception ex)
           {
               System.Windows.Forms.MessageBox.Show("Can't Run this Cmd, Please Check your Link.\n" + ex.ToString());
           }
       }
       public static void ShowFile_In_Explorer(string ppath)
       {

           if (File.Exists(ppath))
           {
               // combine the arguments together
               // it doesn't matter if there is a space after ','
               string argument = "/select, \"" + ppath + "\"";
               System.Diagnostics.Process.Start("explorer.exe", argument);
           }
           else if (Directory.Exists(ppath))
           {

               DirectoryInfo dr = new DirectoryInfo(ppath);
               string argument = "/select, \"" + dr.Parent.FullName + "\"";
               System.Diagnostics.Process.Start("explorer.exe", argument);
           }
           else
           {
               System.Windows.Forms.MessageBox.Show("Path " + Environment.NewLine +
                   ppath + Environment.NewLine +
                   "not Exists!" + Environment.NewLine +
                   "Cheked your Path");
           }

       }

       public static xItem xGetxItemFormPath(string ppath)
       {
           xItem iitem = new xItem();
           if (ppath.Length == 3)
           {
               DriveInfo adrive = GetDriveInfo(ppath);
               iitem.Text = adrive.Name + " [" + adrive.VolumeLabel + "]";
               iitem.Text1 = xFileSize_ToString(adrive.AvailableFreeSpace) + " free of " +
                               xFileSize_ToString(adrive.TotalSize);
               iitem.Img = xBitmapApi.GetIcon(adrive.Name).ToBitmap();
               iitem.Tag = adrive;
           }
           else
           {
               if (IsFile(ppath))
               {
                   FileInfo afileInfo = new FileInfo(ppath);
                   iitem.Text = afileInfo.Name;
                   iitem.Text1 = xFileSize_ToString(afileInfo.Length) + " (" + afileInfo.Extension + ")";
                   iitem.Tag = afileInfo;
                   try
                   {
                       iitem.Img = xBitmapApi.GetIcon(ppath).ToBitmap();
                   }
                   catch (Exception ex)
                   {
                       iitem.Img = new Icon(SystemIcons.Error, SystemInformation.SmallIconSize).ToBitmap();
                   }
               }
               else
               {
                   DirectoryInfo adirectoryInfo = new DirectoryInfo(ppath);
                   iitem.Text = adirectoryInfo.Name;
                   iitem.Tag = adirectoryInfo;
                   iitem.Img = xBitmapApi.GetIcon(adirectoryInfo.FullName).ToBitmap();
               }
           }
           return iitem;
       }

       public static string xFileSize_ToString(long bytes)
       {
           // long bytes = fi.Length;
           string[] sizes = { "Bytes", "Kb", "Mb", "Gb", "Tb" };
           if (bytes == 0)
               return "0 Bytes";
           int i = (int)(Math.Floor(Math.Log(bytes) / Math.Log(1024)));
           return Math.Round(bytes / Math.Pow(1024, i), 2) + " " + sizes[i];
       }

       public static string xDoubleName1(string xpath)
       {
           string str = "";
           int i = 1;
           FileInfo afile = new FileInfo(xpath);
           if (afile.Exists)
           {
               while (xDoubleName2(xpath + "_" + i))
               {
                   i++;
               }
           }
           return str + "_" + i;
       }
       private static bool xDoubleName2(string xstr)
       {
           bool bln = false;
           FileInfo afile = new FileInfo(xstr);
           if (afile.Exists) bln = true;
           return bln;
       }

       public static string Double_FileName(string pfullpath, bool pIsfile)
       {
           string srlt = "";
           int i = 2;
           bool b = true;
           if (pIsfile)
           {
               FileInfo fi = new FileInfo(pfullpath);
               while (b)
               {
                   srlt = Path.GetFileNameWithoutExtension(pfullpath) + "_" + i.ToString() + fi.Extension;
                   if (new FileInfo(fi.Directory + "\\" + srlt).Exists) i++;
                   else b = false;
               }
           }
           else
           {
               DirectoryInfo dir = new DirectoryInfo(pfullpath);
               while (b)
               {
                   srlt = dir.FullName + "_" + i.ToString();
                   if ((new DirectoryInfo(srlt)).Exists) i++;
                   else b = false;
               }

           }
           return srlt;
       }
     
       public static string GetShortcutTarget_FileStream(string file)
       {
           try
           {
               if (System.IO.Path.GetExtension(file).ToLower() != ".lnk")
               {
                   throw new Exception("Supplied file must be a .LNK file");
               }

               FileStream fileStream = File.Open(file, FileMode.Open, FileAccess.Read);
               using (System.IO.BinaryReader fileReader = new BinaryReader(fileStream))
               {
                   fileStream.Seek(0x14, SeekOrigin.Begin);     // Seek to flags
                   uint flags = fileReader.ReadUInt32();        // Read flags
                   if ((flags & 1) == 1)
                   {                      // Bit 1 set means we have to
                                          // skip the shell item ID list
                       fileStream.Seek(0x4c, SeekOrigin.Begin); // Seek to the end of the header
                       uint offset = fileReader.ReadUInt16();   // Read the length of the Shell item ID list
                       fileStream.Seek(offset, SeekOrigin.Current); // Seek past it (to the file locator info)
                   }

                   long fileInfoStartsAt = fileStream.Position; // Store the offset where the file info
                   // structure begins
                   uint totalStructLength = fileReader.ReadUInt32(); // read the length of the whole struct
                   fileStream.Seek(0xc, SeekOrigin.Current); // seek to offset to base pathname
                   uint fileOffset = fileReader.ReadUInt32(); // read offset to base pathname
                   // the offset is from the beginning of the file info struct (fileInfoStartsAt)
                   fileStream.Seek((fileInfoStartsAt + fileOffset), SeekOrigin.Begin); // Seek to beginning of
                   // base pathname (target)
                   long pathLength = (totalStructLength + fileInfoStartsAt) - fileStream.Position - 2; // read
                   // the base pathname. I don't need the 2 terminating nulls.
                   char[] linkTarget = fileReader.ReadChars((int)pathLength); // should be unicode safe
                   var link = new string(linkTarget);

                   int begin = link.IndexOf("\0\0");
                   if (begin > -1)
                   {
                       int end = link.IndexOf("\\\\", begin + 2) + 2;
                       end = link.IndexOf('\0', end) + 1;

                       string firstPart = link.Substring(0, begin);
                       string secondPart = link.Substring(end);

                       return firstPart + secondPart;
                   }
                   else
                   {
                       return link;
                   }
               }
           }
           catch
           {
               return "";
           }
       }

       public static int xComparableString(string s1, string s2)
       {
           if (s1.Length == 0 && s2.Length == 0) return 0;
           if (s1.Length == 0 && s2.Length > 0) return -1;
           if (s1.Length > 0 && s2.Length == 0) return 1;

           int i = 0;
           char[] c1 = s1.ToLower().ToCharArray();
           char[] c2 = s2.ToLower().ToCharArray();
           int aa = 0;
           while (true)
           {
               i = c1[aa].CompareTo(c2[aa]);
               if (i != 0) break;
               if (aa == c1.Length - 1 || aa == c2.Length - 1) break;
               aa++;
           }
           return i;
       }
      
       public static DriveInfo GetDriveInfo(string ppath)
       {
           DriveInfo flag = null;
           foreach (DriveInfo driveInfo in DriveInfo.GetDrives())
           {
               if (driveInfo.Name == ppath)
               {
                   flag = driveInfo;
                   break;
               }
           }
           return flag;
       }

       public unsafe static string xBo_Dau_TiengViet(string s)
       {
           string[] pattern = {
               "(á|à|ả|ã|ạ|ă|ắ|ằ|ẳ|ẵ|ặ|â|ấ|ầ|ẩ|ẫ|ậ)",
                  "đ",
                  "(é|è|ẻ|ẽ|ẹ|ê|ế|ề|ể|ễ|ệ)",
                  "(í|ì|ỉ|ĩ|ị)",
                  "(ó|ò|ỏ|õ|ọ|ô|ố|ồ|ổ|ỗ|ộ|ơ|ớ|ờ|ở|ỡ|ợ)",
                  "(ú|ù|ủ|ũ|ụ|ư|ứ|ừ|ử|ữ|ự)",
                  "(ý|ỳ|ỷ|ỹ|ỵ)"};
           char[] replaceChar = { 'a', 'd', 'e', 'i', 'o', 'u','y',
   'A', 'D', 'E', 'I', 'O', 'U', 'Y'};

           fixed (char* ptrChar = replaceChar)
           {
               for (int i = 0; i < pattern.Length; i++)
               {
                   MatchCollection matchs = Regex.Matches(s, pattern[i], RegexOptions.IgnoreCase);
                   foreach (Match m in matchs)
                   {
                       char ch = char.IsLower(m.Value[0]) ? *(ptrChar + i) : *(ptrChar + i + 7);
                       s = s.Replace(m.Value[0], ch);
                   }
               }
           }
           return s;
       }

       public static string xBo_Dau_TiengViet2(string s)
       {
           Regex regex = new Regex("\\p{IsCombiningDiacriticalMarks}+");
           string temp = s.Normalize(NormalizationForm.FormD);
           return regex.Replace(temp, String.Empty).Replace('\u0111', 'd').Replace('\u0110', 'D');
       }

       #region Checked File is ...
       public static bool IsFolder(string ppath)
       {
           bool flag = false;
           FileAttributes attr = File.GetAttributes(ppath);
           //detect whether its a directory or file
           if ((attr & FileAttributes.Directory) == FileAttributes.Directory)
               flag = true;
           else
               flag = false;
           return flag;
       }
       public static bool IsFile(string ppath)
       {
           if (ppath == "") return false;
           bool flag = false;
           try
           {
               FileAttributes attr = File.GetAttributes(ppath);

               //detect whether its a directory or file
               if ((attr & FileAttributes.Directory) == FileAttributes.Directory)
                   flag = true;
               else
                   flag = false;
           }
           catch (FileNotFoundException e) { }
           return !flag;
       }

       public static bool isDrive(string ppath)
       {
           return ppath.Length == 3;
       }

       public static bool isReviewImage(string ppath)
       {
           bool flag = false;
           if (!File.Exists(ppath) && !IsFile(ppath)) return false;
           FileInfo fileInfo = new FileInfo(ppath);
           string str = ".ts .MOV .MPEG-1 .MPEG-2 .MPEG4 .MP4 .MPG .AVI .WMV .MPEGPS .FLV 3GPP .3gp2 .WebM .rm" + // VideoFile =;
                       ".png .gif .png .jpg .jpeg .jfif .pjpeg .pjp .webp .bmp .ico, .cur .tif .tiff .lnk";// imageFile

           flag = str.ToLower().Contains(fileInfo.Extension.ToLower());
           return flag;
       }
       public static bool isVideo(string ppath)
       {
           FileInfo pfileInfo = new FileInfo(ppath);
           bool flag = false;
           string str = ".ts .MOV .MPEG-1 .MPEG-2 .MPEG4 .MP4 .MPG .AVI .WMV .MPEGPS .FLV 3GPP .3gp2 .WebM .rm"; // VideoFile =;
           flag = str.ToLower().Contains(pfileInfo.Extension.ToLower());
           return flag;
       }
       public static bool isImage(string pfullname)
       {
           FileInfo pfileInfo = new FileInfo(pfullname);
           bool flag = false;
           string str = ".png .gif .png .jpg .jpeg .jfif .pjpeg .pjp .webp .bmp .ico, .cur .tif .tiff";// +// imageFile

           flag = str.ToLower().Contains(pfileInfo.Extension.ToLower());
           return flag;
       }

       public static bool IsZip(string ppath)
       {
           string ZipFile = ".zip .7z"; // Using Extract with Window Zip file
           bool flag = false;
           if (System.IO.Path.HasExtension(ppath))
           {
               if (ZipFile.Contains(System.IO.Path.GetExtension(ppath)))
                   flag = true;
           }
           return flag;
       }
       public static bool isLinkFile(string ppath)
       {
           if (!IsFile(ppath)) { return false; }
           bool flag = false;
           string ss = Path.GetExtension(ppath);
           flag = (Path.GetExtension(ppath).ToLower() == ".lnk");

           return flag;
       }
       public static bool isAccessDenied(string ppath)
       {
           bool flag = true;
           FileInfo fileInfo = new FileInfo(ppath);
           if (fileInfo.Name.ToUpper().Contains("RECYCLE.BIN")) return true;
           if (fileInfo.Name.ToUpper().Contains("RECYCLE.BIN")) return true;
           if (fileInfo.Name.ToLower().Contains("desktop.ini")) return true;

           if (IsFolder(fileInfo.FullName) == false)
           {
               try
               {
                   FileStream file = fileInfo.OpenRead();
                   flag = false;
                   file.Close();
               }
               catch { }
           }
           else
           {
               try
               {
                   int i = Directory.GetFiles(fileInfo.FullName).Length;
                   flag = false;
               }
               catch { }
           }
           return flag;
       }
       #endregion

   }
 
