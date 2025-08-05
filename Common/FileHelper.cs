using MwFramework.ManagerService;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Windows.Shapes;
using System.Xml.Serialization;

namespace MXSDC2023.Common
{
    /// <summary>
    /// 文件操作辅助
    /// </summary>
    public class FileHelper
    {
        /// <summary>
        /// 读取XML文件并反序列化为实例对象
        /// </summary>
        /// <param name="xmlFilePath">文件路径</param>
        /// <returns>对象实例</returns>
        public static T ReadXML<T>(string xmlFilePath)
            where T : class
        {
            T object4Read = null;
            if (!File.Exists(xmlFilePath))
            {
                return default;
            }

            FileStream stream = null;
            try
            {
                stream = new FileStream(xmlFilePath, FileMode.Open);
                var serializer = new XmlSerializer(typeof(T));
                object4Read = serializer.Deserialize(stream) as T;
                return object4Read;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                stream?.Close();
                stream?.Dispose();
            }
        }

        /// <summary>
        /// 实例对象序列化并保存为XML文件
        /// </summary>
        /// <param name="myDs">序列化对象</param>
        /// <param name="xmlFilePath">文件路径</param>
        /// <returns>成功/失败</returns>
        public static bool WriteXML<T>(T myDs, string xmlFilePath)
            where T : class
        {
            bool flag = true;
            StreamWriter writer = null;
            try
            {
                var serializer = new XmlSerializer(myDs.GetType());
                writer = new StreamWriter(xmlFilePath, false);
                serializer.Serialize(writer, myDs);
            }
            catch (Exception)
            {
                flag = false;
            }
            finally
            {
                writer?.Close();
                writer?.Dispose();
            }

            return flag;
        }


        public static async Task<bool> WriteXMLAsync<T>(T myDs, string xmlFilePath) where T : class
        {
            try
            {
                using (var fileStream = new FileStream(
                    xmlFilePath,
                    FileMode.Create,
                    FileAccess.Write,
                    FileShare.None,
                    bufferSize: 4096,
                    useAsync: true)) // 启用异步I/O
                {
                    await Task.Run(() =>
                    {
                        var serializer = new XmlSerializer(typeof(T));
                        serializer.Serialize(fileStream, myDs);
                    }).ConfigureAwait(false);
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 保存为TXT文件
        /// </summary>
        /// <param name="data">存储内容</param>
        /// <param name="txtPath">存储路径</param>
        /// <returns></returns>
        public static bool WriteTXT(string data, string txtPath)
        {
            // 使用 using 语句自动管理 FileStream 和 StreamWriter 的资源释放
            using (FileStream fs = new FileStream(txtPath, FileMode.Create))
            using (StreamWriter sw = new StreamWriter(fs, Encoding.Default))
            {
                sw.Write(data);
            }
            return true;
        }

        /// <summary>
        /// 读取文件内容
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="txtPath"></param>
        /// <returns></returns>
        public static object ReadXMLBackObject<T>(string txtPath)
        {
            object obj = null;
            // 使用 using 语句自动管理 FileStream 的关闭
            // 当离开 using 块的作用域时，fileStream 会自动调用 Dispose 方法，Dispose 方法内部会调用 Close
            using (FileStream fileStream = new FileStream(txtPath, FileMode.Open))
            {
                try
                {
                    XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
                    obj = xmlSerializer.Deserialize(fileStream);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return obj;
        }


        /// <summary>
        /// 读取文件内容
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="txtPath"></param>
        /// <returns></returns>
        public static object ReadXMLBackObject(string txtPath, Type parameterType)
        {
            object obj = null;
            // 使用 using 语句自动管理 FileStream 的关闭
            // 当离开 using 块的作用域时，fileStream 会自动调用 Dispose 方法，Dispose 方法内部会调用 Close
            using (FileStream fileStream = new FileStream(txtPath, FileMode.Open))
            {
                try
                {
                    XmlSerializer xmlSerializer = new XmlSerializer(parameterType);
                    obj = xmlSerializer.Deserialize(fileStream);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            return obj;
        }

        /// <summary>
        /// 保存数据为CSV
        /// </summary>
        /// <param name="parentPath">父路径</param>
        /// <param name="path">文件名</param>
        /// <param name="text">数据</param>
        public static void WriteDataCSV(string parentPath , string path, List<string> text)
        {
            FileStream fs = null;
            try
            {
                if (!Directory.Exists(parentPath))
                {
                    Directory.CreateDirectory(parentPath);
                }
                path = string.Join("\\", parentPath, path);
                fs = new FileStream(path, FileMode.Append);
                StreamWriter sw = new StreamWriter(fs, Encoding.UTF8);
                foreach (var item in text)
                {
                    sw.WriteLine(item);
                }
                sw.Flush();
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                fs?.Close();
            }
        }

        /// <summary>
        /// 保存数据为CSV
        /// </summary>
        /// <param name="path">文件路径</param>
        /// <param name="text">数据</param>
        public static void WriteDataCSV(string path, List<string> text)
        {
            FileStream fs = null;
            try
            {
                fs = new FileStream(path, FileMode.OpenOrCreate);
                StreamWriter sw = new StreamWriter(fs, Encoding.UTF8);
                foreach (var item in text)
                {
                    sw.WriteLine(item);
                }
                sw.Flush();
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                fs?.Close();
            }
        }

        /// <summary>
        /// 读取CSV数据
        /// </summary>
        /// <param name="parentPath">父路径</param>
        /// <param name="path">文件名</param>
        /// <returns>数据</returns>
        public static List<string> ReadDataCSV(string parentPath, string path)
        {
            FileStream fs = null;
            List<string> result = new List<string>();
            try
            {
                if (!Directory.Exists(parentPath))
                {
                    Directory.CreateDirectory(parentPath);
                }
                path = string.Join("\\", parentPath, path);
                StreamReader sr = new StreamReader(path, Encoding.UTF8);
                string line = "";
                var data = "";
                while ((line = sr.ReadLine()) != null)
                {
                    if (line == "")
                    {
                        result.Add(data);
                        data = "";
                    }

                    data += line;
                }

                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                fs?.Close();
            }
        }
    }
}
