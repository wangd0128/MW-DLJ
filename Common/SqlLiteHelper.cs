using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Common
{
    public class SqlLiteHelper
    {
        public static SQLiteConnection conn;

        /// <summary>
        /// 创建数据库文件
        /// </summary>
        /// <param name="path">创建地址</param>
        /// <returns>是否创建成功</returns>
        public static bool NewDBFile(string path)
        {
            //private static readonly string connstr =$"Data Source={CommonDll.ProjectStaticObject.EnvironmentPath}\\SmartPlatform.db;password=121314" ;
            //CraptoStream.Decrypt(ConfigurationManager.ConnectionStrings["connString"].ToString());
            try
            {
                SQLiteConnection.CreateFile(path);
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 创建数据库表
        /// </summary>
        /// <param name="tableName">表名</param>
        /// <param name="nameDic">列表设计</param>
        /// <param name="dataSource">数据库地址</param>
        /// <returns>执行SQL语句受影响行数</returns>
        public static int NewDBTable(string tableName, Dictionary<string, Type> nameDic, string dataSource)
        {
            try
            {
                conn = new SQLiteConnection($"Data Source={dataSource}");
                SQLiteCommand cmd = new SQLiteCommand(conn);
                string slqStr = $"create table if not exists {tableName}(ID INTEGER PRIMARY KEY autoincrement NOT NULL,";
                foreach (var item in nameDic)
                {
                    slqStr += GetBaseNameAndType(item.Key, item.Value);
                }
                slqStr = slqStr.Remove(slqStr.Length - 1, 1);
                slqStr += ")";
                cmd.CommandText = slqStr;
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn?.Close();
            }
        }

        /// <summary>
        /// 根据类型增加连接字段
        /// </summary>
        /// <param name="varName">字段名称</param>
        /// <param name="varType">类型</param>
        /// <returns>字符串</returns>
        private static string GetBaseNameAndType(string varName, Type varType)
        {
            string sql = "";

            switch (varType.Name)
            {
                case "Int32":
                    sql = varName + " " + "DECIMAL(0, 4),";
                    break;
                case "UInt32":
                    sql = varName + " " + "DECIMAL(0, 4),";
                    break;
                case "Guid":
                    sql = varName + " " + "GUID,";
                    break;
                case "DateTime":
                    sql = varName + " " + "DATETIME,";
                    break;
                case "Double":
                    sql = varName + " " + "DECIMAL(0, 4),";
                    break;
                case "Single":
                    sql = varName + " " + "DECIMAL(0, 4),";
                    break;
                case "String":
                    sql = varName + " " + "VarChar,";
                    break;
            }

            return sql;
        }

        /// <summary>
        /// 增删改
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="parame"></param>
        /// <returns></returns>
        public static int Update(string sql, string dataSource, SQLiteParameter[] parame = null)
        {
            conn = new SQLiteConnection($"Data Source={dataSource}");
            SQLiteCommand cmd = new SQLiteCommand(sql, conn);
            if (parame != null)
            {
                cmd.Parameters.AddRange(parame);
            }
            try
            {
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                conn?.Close();
            }
        }

        /// <summary>
        /// 获取单一结果
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="dataSource"></param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        public static object GetSingleResult(string sql, string dataSource, SQLiteParameter[] parameters = null)
        {
            conn = new SQLiteConnection($"Data Source={dataSource}");
            SQLiteCommand cmd = new SQLiteCommand(sql, conn);
            if (parameters != null)
            {
                cmd.Parameters.AddRange(parameters);
            }
            try
            {
                conn.Open();
                return cmd.ExecuteScalar();
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                conn?.Close();
            }
        }

        /// <summary>
        /// 带参Reader查询
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="dataSource"></param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        public static SQLiteDataReader GetDataReader(string sql, string dataSource, SQLiteParameter[] parameters = null)
        {

            conn = new SQLiteConnection($"Data Source={dataSource}");
            SQLiteCommand cmd = new SQLiteCommand(sql, conn);
            if (parameters != null)
            {
                cmd.Parameters.AddRange(parameters);
            }
            try
            {
                if (conn.State != ConnectionState.Open)
                {
                    conn.Open();
                }
                return cmd.ExecuteReader(CommandBehavior.CloseConnection);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        /// <summary>
        /// 获取DataSet
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="dataSource">数据源</param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        public static DataSet GetDataSet(string sql, string dataSource, SQLiteParameter[] parameters = null)
        {
            conn = new SQLiteConnection($"Data Source={dataSource}");
            SQLiteCommand cmd = new SQLiteCommand(sql, conn);
            SQLiteDataAdapter ad = new SQLiteDataAdapter(cmd);
            if (parameters != null)
            {
                cmd.Parameters.AddRange(parameters);
            }
            try
            {
                DataSet data = new DataSet();
                conn.Open();
                ad.Fill(data);
                return data;
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                conn?.Close();
            }
        }

        /// <summary>
        /// 基于事务的批量处理
        /// </summary>
        /// <param name="sqlArray">命令数组</param>
        /// <param name="dataSource">数据源</param>
        public static void CommitByTran(string[] sqlArray, string dataSource)
        {
            conn = new SQLiteConnection($"Data Source={dataSource}");
            SQLiteCommand cmd = new SQLiteCommand(conn);
            try
            {
                conn.Open();
                cmd.Transaction = conn.BeginTransaction();
                for (int i = 0; i < sqlArray.Length; i++)
                {
                    cmd.CommandText = sqlArray[i];
                    cmd.ExecuteNonQuery();
                }
                cmd.Transaction.Commit();
            }
            catch (Exception ex)
            {
                if (cmd.Transaction != null)
                {
                    cmd.Transaction.Rollback();
                    cmd.Transaction = null;
                }

                throw ex;
            }
            finally
            {
                if (cmd.Transaction != null) cmd.Transaction = null;
                if (conn != null) conn.Close();
            }
        }

        /// <summary>
        /// 基于事务提交带参sql语句
        /// </summary>
        /// <param name="sqlInfos"></param>
        /// <param name="dataSource">数据源</param>
        public static void CommitByTran(List<Tuple<string, SQLiteParameter[]>> sqlInfos, string dataSource)
        {

            conn = new SQLiteConnection($"Data Source={dataSource}");
            SQLiteCommand cmd = new SQLiteCommand(conn);
            try
            {
                if (conn.State != ConnectionState.Open)
                {
                    conn.Open();
                }
                cmd.Transaction = conn.BeginTransaction();
                foreach (var item in sqlInfos)
                {
                    cmd.CommandText = item.Item1;
                    if (item.Item2 != null) cmd.Parameters.AddRange(item.Item2);

                    cmd.ExecuteNonQuery();

                }
                cmd.Transaction.Commit();
            }
            catch (Exception ex)
            {
                if (cmd.Transaction != null)
                {
                    cmd.Transaction.Rollback();
                    cmd.Transaction = null;
                }

                throw ex;
            }
            finally
            {
                if (cmd.Transaction != null) cmd.Transaction = null;
                if (conn != null) conn.Close();

            }
        }

        /// <summary>
        /// 基于存储过程的单一结果查询
        /// </summary>
        /// <param name="procedureName"></param>
        /// <param name="dataSource">数据源</param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        public static object GetSingleResultByProcedure(string procedureName, string dataSource, SQLiteParameter[] parameters = null)
        {
            conn = new SQLiteConnection($"Data Source={dataSource}");
            SQLiteCommand cmd = new SQLiteCommand(procedureName, conn);
            cmd.CommandType = CommandType.StoredProcedure;//默认sql语句
            if (parameters != null) cmd.Parameters.AddRange(parameters);
            try
            {
                conn.Open();
                return cmd.ExecuteScalar();

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn?.Close();
            }
        }

        /// <summary>
        /// 基于存储过程的增删改
        /// </summary>
        /// <param name="procedureName"></param>
        /// <param name="dataSource">数据源</param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        public static int UpdateByProcedure(string procedureName, string dataSource, SQLiteParameter[] parameters = null)
        {
            conn = new SQLiteConnection($"Data Source={dataSource}");
            SQLiteCommand cmd = new SQLiteCommand(procedureName, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            if (parameters != null) cmd.Parameters.AddRange(parameters);
            try
            {
                if (conn.State != ConnectionState.Open)
                {
                    conn.Open();
                }

                int result = cmd.ExecuteNonQuery();

                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn?.Close();
            }
        }

        /// <summary>
        /// 通过存储过程读取
        /// </summary>
        /// <param name="procedureName"></param>
        /// <param name="dataSource">数据源</param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        public static SQLiteDataReader GetReadByProcedure(string procedureName, string dataSource, SQLiteParameter[] parameters = null)
        {
            conn = new SQLiteConnection($"Data Source={dataSource};password=121314");
            SQLiteCommand cmd = new SQLiteCommand(procedureName, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            if (parameters != null) cmd.Parameters.AddRange(parameters);
            try
            {
                conn.Open();
                return cmd.ExecuteReader(CommandBehavior.CloseConnection);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn?.Close();
            }
        }
    }
}
