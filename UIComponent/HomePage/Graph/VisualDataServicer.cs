using MaxWellData;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.Common;
using MXSDC2023.Device.BBD;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace MXSDC2023.UIComponent.HomePage.Graph
{
    /// <summary>
    /// 可视化数据交互
    /// </summary>
    public class VisualDataServicer
    {
        private const string DBDirectory = @"D:\DB";

        /// <summary>
        /// 监控项
        /// </summary>
        private readonly List<string> _monitorItemList = new List<string>()
        {
            "CDA总气压1",
            "CDA总气压2",
            "清洗气压",
            "厂务水压",
            "上料手臂真空",
            "下料手臂真空",
            "磨刀板1真空",
            "磨刀板2真空",
            "清洗吸盘真空",
            "加工物真空",
            "加工盘真空",
            "Z1_BLADE温度",
            "Z1_主轴冷却水温度",
            "Z2_BLADE温度",
            "Z2_主轴冷却水温度",
            "接触测高电压",
            "主轴1NCS电压",
            "主轴2NCS电压",
            "切割水电阻率",
            "Z1_BLADE流量",
            "Z1_SHOWER流量",
            "Z1_SPARY流量",
            "Z2_BLADE流量",
            "Z2_SHOWER流量",
            "Z2_SPARY流量",
            "清洗水流量",
            "Z1_主轴冷却水流量",
            "Z2_主轴冷却水流量",
            "Z1主轴电流",
            "Z2主轴电流",
            "Z1主轴转速",
            "Z2主轴转速",
            "Z1_BBD光亮值",
            "Z2_BBD光亮值",
        };

        public event Action<bool, int> BBDChanged;

        private static VisualDataServicer _visualDataServicer;
        private static object locker = new object();
        private string theoreticallyDataPath;
        private string filePath = string.Empty;
        private double z1LightValue;
        private double z2LightValue;
        private Sodron_BBDDevice sODRON_BBDAPI;
        private SemaphoreSlim semaphoreSlim = null;
        private CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();

        /// <summary>
        /// 数据采集的队列
        /// </summary>
        [XmlIgnore]
        public ConcurrentQueue<Tuple<string, DateTime, double>> DataCollects = new ConcurrentQueue<Tuple<string, DateTime, double>>();

        /// <summary>
        /// 当前选中采集的数据名称
        /// </summary>
        [XmlIgnore]
        public List<string> SelectDataTitle = new List<string>();

        public static VisualDataServicer Instance
        {
            get
            {
                if (_visualDataServicer is null)
                {
                    lock (locker)
                    {
                        if (_visualDataServicer is null)
                        {
                            _visualDataServicer = new VisualDataServicer();
                        }
                    }
                }
                return _visualDataServicer;
            }
        }

        private VisualDataServicer()
        {
            //this.filePath = Path.Combine(VisualDataServicer.dbDirectory, DateTime.Now.ToString("yyyyMM") + ".db");
            this.filePath = Path.Combine(DBDirectory, "VisualTempData.db");
            // this.sODRON_BBDAPI = IoC.Get<Sodron_BBDDevice>();
            DeviceManager.Instance.BBDControler.LightValueChange += LightValueChange;
            this.semaphoreSlim = new SemaphoreSlim(1, 1);
        }

        /// <summary>
        /// 创建数据库
        /// </summary>
        public void CreateDB()
        {
            this.semaphoreSlim.Wait();
            try
            {
                if (!Directory.Exists(DBDirectory))
                {
                    Directory.CreateDirectory(DBDirectory);
                }

                if (!File.Exists(this.filePath))
                {
                    SqlLiteHelper.NewDBFile(this.filePath);
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                this.semaphoreSlim.Release();
            }
        }

        /// <summary>
        /// 创建数据表
        /// </summary>
        /// <param name="fileName">表名</param>
        /// <param name="columns">行列字典</param>
        public void CreateDataTable(string fileName, Dictionary<string, Type> columns)
        {
            this.semaphoreSlim.Wait();
            try
            {
                Dictionary<string, string> sqlStrDic = new Dictionary<string, string>();

                foreach (string monitorItem in _monitorItemList)
                {
                    SqlLiteHelper.NewDBTable(monitorItem, columns, filePath);

                    //索引名
                    string indexName = $"Group_Index_{monitorItem.Replace(" ", "_")}";

                    string sqlStr = $"SELECT count(*) FROM sqlite_master WHERE type='index' and name='{indexName}'";

                    var resObj = SqlLiteHelper.GetSingleResult(sqlStr, this.filePath);

                    var indexNotExit = int.Parse(resObj.ToString()) == 0;

                    if (indexNotExit)
                    {
                        string sqlIndex = $"CREATE INDEX {indexName} ON {monitorItem} (Name,Date)";
                        SqlLiteHelper.Update(sqlIndex, this.filePath);
                    }
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                this.semaphoreSlim.Release();
            }
        }

        private Task _monitorDataTask = null;

        /// <summary>
        /// 实时写入数据
        /// </summary>
        /// <param name="retedCurrent">主轴额定电流</param>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public void RecordPressureData(double retedCurrent = 0.0)
        {
            if (this._monitorDataTask != null)
            {
                return;
            }
            try
            {
                this._monitorDataTask = new Task(() =>
                {
                    List<Tuple<string, DateTime, double>> dataList = new List<Tuple<string, DateTime, double>>();
                    while (!this._cancellationTokenSource.Token.IsCancellationRequested)
                    {
                        try
                        {

                            for (int i = 0; i < 10; i++)
                            {
                                AddDataToCollection(dataList, new Tuple<string, DateTime, double>("CDA总气压1", Convert.ToDateTime(DateTime.Now.ToString("G")), Math.Round(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_40, 3)));
                                AddDataToCollection(dataList, new Tuple<string, DateTime, double>("CDA总气压2", Convert.ToDateTime(DateTime.Now.ToString("G")), Math.Round(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_41, 3)));
                                AddDataToCollection(dataList, new Tuple<string, DateTime, double>("清洗气压", Convert.ToDateTime(DateTime.Now.ToString("G")), Math.Round(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_74, 3)));
                                AddDataToCollection(dataList, new Tuple<string, DateTime, double>("厂务水压", Convert.ToDateTime(DateTime.Now.ToString("G")), Math.Round(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_57, 3)));
                                AddDataToCollection(dataList, new Tuple<string, DateTime, double>("上料手臂真空", Convert.ToDateTime(DateTime.Now.ToString("G")), Math.Round(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_42, 3)));
                                AddDataToCollection(dataList, new Tuple<string, DateTime, double>("下料手臂真空", Convert.ToDateTime(DateTime.Now.ToString("G")), Math.Round(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_43, 3)));
                                AddDataToCollection(dataList, new Tuple<string, DateTime, double>("磨刀板1真空", Convert.ToDateTime(DateTime.Now.ToString("G")), Math.Round(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_44, 3)));
                                AddDataToCollection(dataList, new Tuple<string, DateTime, double>("磨刀板2真空", Convert.ToDateTime(DateTime.Now.ToString("G")), Math.Round(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_71, 3)));
                                AddDataToCollection(dataList, new Tuple<string, DateTime, double>("清洗吸盘真空", Convert.ToDateTime(DateTime.Now.ToString("G")), Math.Round(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_45, 3)));
                                AddDataToCollection(dataList, new Tuple<string, DateTime, double>("加工物真空", Convert.ToDateTime(DateTime.Now.ToString("G")), Math.Round(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_46, 3)));
                                AddDataToCollection(dataList, new Tuple<string, DateTime, double>("加工盘真空", Convert.ToDateTime(DateTime.Now.ToString("G")), Math.Round(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_47, 3)));
                                AddDataToCollection(dataList, new Tuple<string, DateTime, double>("Z1 BLADE温度", Convert.ToDateTime(DateTime.Now.ToString("G")), Math.Round(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_48, 3)));
                                AddDataToCollection(dataList, new Tuple<string, DateTime, double>("Z1 主轴冷却水温度", Convert.ToDateTime(DateTime.Now.ToString("G")), Math.Round(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_49, 3)));
                                AddDataToCollection(dataList, new Tuple<string, DateTime, double>("Z2 BLADE温度", Convert.ToDateTime(DateTime.Now.ToString("G")), Math.Round(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_50, 3)));
                                AddDataToCollection(dataList, new Tuple<string, DateTime, double>("Z2 主轴冷却水温度", Convert.ToDateTime(DateTime.Now.ToString("G")), Math.Round(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_51, 3)));
                                AddDataToCollection(dataList, new Tuple<string, DateTime, double>("接触测高电压", Convert.ToDateTime(DateTime.Now.ToString("G")), Math.Round(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_52, 3)));
                                AddDataToCollection(dataList, new Tuple<string, DateTime, double>("主轴1NCS电压", Convert.ToDateTime(DateTime.Now.ToString("G")), Math.Round(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_54, 3)));
                                AddDataToCollection(dataList, new Tuple<string, DateTime, double>("主轴2NCS电压", Convert.ToDateTime(DateTime.Now.ToString("G")), Math.Round(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_55, 3)));
                                AddDataToCollection(dataList, new Tuple<string, DateTime, double>("切割水电阻率", Convert.ToDateTime(DateTime.Now.ToString("G")), Math.Round(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_73, 3)));
                                AddDataToCollection(dataList, new Tuple<string, DateTime, double>("Z1 BLADE流量", Convert.ToDateTime(DateTime.Now.ToString("G")), Math.Round(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_60, 3)));
                                AddDataToCollection(dataList, new Tuple<string, DateTime, double>("Z1 SHOWER流量", Convert.ToDateTime(DateTime.Now.ToString("G")), Math.Round(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_61, 3)));
                                AddDataToCollection(dataList, new Tuple<string, DateTime, double>("Z1 SPARY流量", Convert.ToDateTime(DateTime.Now.ToString("G")), Math.Round(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_62, 3)));
                                AddDataToCollection(dataList, new Tuple<string, DateTime, double>("Z2 BLADE流量", Convert.ToDateTime(DateTime.Now.ToString("G")), Math.Round(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_64, 3)));
                                AddDataToCollection(dataList, new Tuple<string, DateTime, double>("Z2 SHOWER流量", Convert.ToDateTime(DateTime.Now.ToString("G")), Math.Round(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_65, 3)));
                                AddDataToCollection(dataList, new Tuple<string, DateTime, double>("Z2 SPARY流量", Convert.ToDateTime(DateTime.Now.ToString("G")), Math.Round(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_66, 3)));
                                AddDataToCollection(dataList, new Tuple<string, DateTime, double>("清洗水流量", Convert.ToDateTime(DateTime.Now.ToString("G")), Math.Round(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_68, 3)));
                                AddDataToCollection(dataList, new Tuple<string, DateTime, double>("Z1 主轴冷却水流量", Convert.ToDateTime(DateTime.Now.ToString("G")), Math.Round(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_69, 3)));
                                AddDataToCollection(dataList, new Tuple<string, DateTime, double>("Z2 主轴冷却水流量", Convert.ToDateTime(DateTime.Now.ToString("G")), Math.Round(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_70, 3)));
                                AddDataToCollection(dataList, new Tuple<string, DateTime, double>("Z1主轴电流", Convert.ToDateTime(DateTime.Now.ToString("G")), Math.Round(OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[5].ActTrq * retedCurrent * 0.01, 3)));
                                AddDataToCollection(dataList, new Tuple<string, DateTime, double>("Z2主轴电流", Convert.ToDateTime(DateTime.Now.ToString("G")), Math.Round(OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[6].ActTrq * retedCurrent * 0.01, 3)));
                                AddDataToCollection(dataList, new Tuple<string, DateTime, double>("Z1主轴转速", Convert.ToDateTime(DateTime.Now.ToString("G")), Math.Round(OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[5].ActPos, 0)));
                                AddDataToCollection(dataList, new Tuple<string, DateTime, double>("Z2主轴转速", Convert.ToDateTime(DateTime.Now.ToString("G")), Math.Round(OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[6].ActPos, 0)));
                                AddDataToCollection(dataList, new Tuple<string, DateTime, double>("Z1 BBD光亮值", Convert.ToDateTime(DateTime.Now.ToString("G")), z1LightValue));
                                AddDataToCollection(dataList, new Tuple<string, DateTime, double>("Z2 BBD光亮值", Convert.ToDateTime(DateTime.Now.ToString("G")), z2LightValue));

                                Thread.Sleep(1000);
                            }

                            WriteDataList("MonitorItem", dataList);

                            dataList.Clear();

                        }
                        catch (Exception ex)
                        {
                            LogService.LogInfoException(ex);
                        }
                    }


                }, this._cancellationTokenSource.Token, TaskCreationOptions.LongRunning);
                this._monitorDataTask.Start();
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 增加数据到写入数据库的临时Cache和安全队列
        /// </summary>
        /// <param name="collection">集合</param>
        /// <param name="data">需要增加到集合的数据</param>
        private void AddDataToCollection(List<Tuple<string, DateTime, double>> collection, Tuple<string, DateTime, double> data)
        {
            collection.Add(data);
            if (SelectDataTitle != null && SelectDataTitle.Count != 0)
            {
                foreach (var item in SelectDataTitle)
                {
                    if (item.Equals(data.Item1))
                    {
                        var queueData = new Tuple<string, DateTime, double>(data.Item1, data.Item2, data.Item3);
                        DataCollects.Enqueue(queueData);
                    }
                }
            }
        }

        /// <summary>
        /// 每5分钟删除一次过期数据
        /// </summary>
        /// <param name="stateInfo">表名</param>
        public void CycleDeletion(object stateInfo)
        {
            Timer timer = new Timer(new TimerCallback(DeleteExpiredData), stateInfo, 0, 1000 * 60 * 5);
        }

        /// <summary>
        /// 删除过期数据
        /// </summary>
        /// <param name="stateInfo">表名</param>
        public void DeleteExpiredData(object stateInfo)
        {
            try
            {
                CheckDataBase();

                this.semaphoreSlim.Wait();

                List<Tuple<string, SQLiteParameter[]>> sqlDelete = new List<Tuple<string, SQLiteParameter[]>>();

                foreach (string tableName in _monitorItemList)
                {
                    string sqlStr = $"DELETE FROM {tableName} where Date<@ExpiredDateTime";

                    SQLiteParameter[] parameters = new SQLiteParameter[]
                    {
                    new SQLiteParameter("@ExpiredDateTime",DateTime.Now.AddDays(-7)),
                    };

                    sqlDelete.Add(new Tuple<string, SQLiteParameter[]>(sqlStr, parameters));
                }

                SqlLiteHelper.CommitByTran(sqlDelete, this.filePath);
                sqlDelete.Clear();
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
            finally
            {
                this.semaphoreSlim.Release();
            }
        }

        /// <summary>
        /// 批量写入监控数据
        /// </summary>
        /// <param name="tableName">表名称</param>
        /// <param name="dataList">数据集</param>
        public void WriteDataList(string tableName, List<Tuple<string, DateTime, double>> dataList)
        {
            this.semaphoreSlim.Wait();

            try
            {
                //根据数据名插入指定表格
                Dictionary<string, string> sqlStrDic = new Dictionary<string, string>();

                foreach (string monitorItem in _monitorItemList)
                {
                    string sqlStr = $"insert into {monitorItem}(Name,Date,Value) values(@Name,@Date,@Value)";

                    sqlStrDic.Add(monitorItem, sqlStr);
                }

                List<Tuple<string, SQLiteParameter[]>> sqlInfos = new List<Tuple<string, SQLiteParameter[]>>();

                foreach (var data in dataList)
                {
                    SQLiteParameter[] parameters = new SQLiteParameter[]
                    {
                        new SQLiteParameter("@Name",data.Item1),
                        new SQLiteParameter("@Date",data.Item2),
                        new SQLiteParameter("@Value",data.Item3),
                    };

                    string header = data.Item1.Replace(" ", "_");

                    sqlInfos.Add(new Tuple<string, SQLiteParameter[]>(sqlStrDic[header], parameters));
                }

                SqlLiteHelper.CommitByTran(sqlInfos, this.filePath);
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
            finally
            {
                this.semaphoreSlim.Release();
            }
        }

        /// <summary>
        /// 获取指定title的数据
        /// </summary>
        /// <param name="title">数据名</param>
        /// <param name="startDatetime">筛选开始日期</param>
        /// <param name="endDatatime">筛选结束日期</param>
        /// <returns>所有数据</returns>
        public List<Tuple<DateTime?, double>> ReadSelecteData(string title, DateTime? startDatetime, DateTime? endDatatime)
        {
            List<Tuple<DateTime?, double>> res = new List<Tuple<DateTime?, double>>();
            SQLiteDataReader reader = null;
            this.semaphoreSlim.Wait();
            try
            {
                SQLiteParameter[] param = new SQLiteParameter[]
                {
                    new SQLiteParameter("@Name",title),
                    new SQLiteParameter("@StartDateTime",startDatetime),
                    new SQLiteParameter("@EndDateTime",endDatatime),
                };

                int Year = (int)endDatatime?.Year - (int)startDatetime?.Year;
                int Month = Year * 12 + (int)endDatatime?.Month - (int)startDatetime?.Month + 1;
                int currentMonth = (int)startDatetime?.Month;
                for (int j = 0; j <= Year; j++)
                {
                    while (Month > 0 && currentMonth <= 12)
                    {
                        string path = Path.Combine(DBDirectory, (startDatetime?.Year + j).ToString() + currentMonth.ToString("D2") + ".db");

                        if (!File.Exists(path))
                        {
                            currentMonth++;
                            Month--;
                            continue;
                        }

                        string tableName = title.Replace(" ", "_");

                        if (endDatatime?.Year == startDatetime?.Year && startDatetime?.Month == endDatatime?.Month)
                        {
                            reader = SqlLiteHelper.GetDataReader($"select * from {tableName} where Name=@Name and Date>=@StartDateTime and Date<=@EndDateTime", path, param);
                        }
                        else
                        {
                            reader = SqlLiteHelper.GetDataReader($"select * from {tableName} where Name=@Name and Date>=@StartDateTime", path, param);
                        }

                        while (reader.Read())
                        {
                            var dateTime = reader["Date"];
                            var value = reader["Value"];
                            if (dateTime is DateTime && (value is double || value is decimal))
                            {
                                res.Add(new Tuple<DateTime?, double>(Convert.ToDateTime(dateTime), Convert.ToDouble(value)));
                            }
                        }
                        currentMonth++;
                        Month--;
                    }
                    currentMonth = 1;
                }

                return res;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                reader?.Close();
                this.semaphoreSlim.Release();
            }
        }

        /// <summary>
        /// 根据数据名获取转换数据
        /// </summary>
        /// <param name="title">选择的数据名</param>
        /// <param name="startDatetime">筛选开始的时间</param>
        /// <param name="endDatatime">筛选结束的时间</param>
        /// <returns>转换为字符串供序列化</returns>
        public List<Tuple<DateTime?, double>> ConvertSelectDataList(string title, DateTime? startDatetime, DateTime? endDatatime)
        {
            List<Tuple<DateTime?, double>> res = new List<Tuple<DateTime?, double>>();
            SQLiteDataReader reader = null;
            this.semaphoreSlim.Wait();

            try
            {
                SQLiteParameter[] param = new SQLiteParameter[]
                {
                    new SQLiteParameter("@Name",title),
                    new SQLiteParameter("@StartDateTime",startDatetime),
                    new SQLiteParameter("@EndDateTime",endDatatime),
                };

                int Year = (int)endDatatime?.Year - (int)startDatetime?.Year;
                int Month = Year * 12 + (int)endDatatime?.Month - (int)startDatetime?.Month + 1;
                int currentMonth = (int)startDatetime?.Month;

                for (int j = 0; j <= Year; j++)
                {
                    while (Month > 0 && currentMonth <= 12)
                    {
                        string path = Path.Combine(DBDirectory, (startDatetime?.Year + j).ToString() + currentMonth.ToString("D2") + ".db");

                        if (!File.Exists(path))
                        {
                            currentMonth++;
                            Month--;
                            continue;
                        }

                        string tableName = title.Replace(" ", "_");

                        if (endDatatime?.Year == startDatetime?.Year && startDatetime?.Month == endDatatime?.Month)
                        {
                            reader = SqlLiteHelper.GetDataReader($"select * from {tableName} where Name=@Name and Date>=@StartDateTime and Date<=@EndDateTime", path, param);
                        }
                        else
                        {
                            reader = SqlLiteHelper.GetDataReader($"select * from {tableName} where Name=@Name and Date>=@StartDateTime", path, param);
                        }

                        while (reader.Read())
                        {
                            var dateTime = reader["Date"];
                            var value = reader["Value"];

                            if (dateTime is DateTime && (value is double || value is decimal))
                            {
                                DateTime time = (DateTime)dateTime;

                                if (value is double)
                                {
                                    res.Add(new Tuple<DateTime?, double>(time, (double)value));
                                }
                                else
                                {
                                    decimal decimalValue = (decimal)value;

                                    double doubleValue = (double)decimalValue;

                                    res.Add(new Tuple<DateTime?, double>(time, doubleValue));
                                }
                            }
                        }

                        currentMonth++;

                        Month--;
                    }
                    currentMonth = 1;
                }

                return res;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                reader?.Close();
                this.semaphoreSlim.Release();
            }
        }

        /// <summary>
        /// 根据数据名获取转换数据
        /// </summary>
        /// <param name="title">选择的数据名</param>
        /// <param name="startDatetime">筛选开始的时间</param>
        /// <param name="endDatatime">筛选结束的时间</param>
        /// <returns>转换为字符串供序列化</returns>
        public string ConvertSelectData(string title, DateTime? startDatetime, DateTime? endDatatime)
        {
            List<Tuple<DateTime?, double>> res = new List<Tuple<DateTime?, double>>();
            SQLiteDataReader reader = null;
            this.semaphoreSlim.Wait();

            try
            {
                SQLiteParameter[] param = new SQLiteParameter[]
                {
                    new SQLiteParameter("@Name",title),
                    new SQLiteParameter("@StartDateTime",startDatetime),
                    new SQLiteParameter("@EndDateTime",endDatatime),
                };

                int Year = (int)endDatatime?.Year - (int)startDatetime?.Year;
                int Month = Year * 12 + (int)endDatatime?.Month - (int)startDatetime?.Month + 1;
                int currentMonth = (int)startDatetime?.Month;

                StringBuilder strBuilder = new StringBuilder();

                for (int j = 0; j <= Year; j++)
                {
                    while (Month > 0 && currentMonth <= 12)
                    {
                        string path = Path.Combine(DBDirectory, (startDatetime?.Year + j).ToString() + currentMonth.ToString("D2") + ".db");

                        if (!File.Exists(path))
                        {
                            currentMonth++;
                            Month--;
                            continue;
                        }

                        string tableName = title.Replace(" ", "_");

                        if (endDatatime?.Year == startDatetime?.Year && startDatetime?.Month == endDatatime?.Month)
                        {
                            reader = SqlLiteHelper.GetDataReader($"select * from {tableName} where Name=@Name and Date>=@StartDateTime and Date<=@EndDateTime", path, param);
                        }
                        else
                        {
                            reader = SqlLiteHelper.GetDataReader($"select * from {tableName} where Name=@Name and Date>=@StartDateTime", path, param);
                        }

                        while (reader.Read())
                        {
                            var dateTime = reader["Date"];
                            var value = reader["Value"];

                            if (dateTime is DateTime && (value is double || value is decimal))
                            {
                                DateTime time = (DateTime)dateTime;

                                strBuilder.Append(time.ToString("yyyy/MM/dd HH:mm:ss"));
                                strBuilder.Append("," + value.ToString());
                            }

                            strBuilder.Append(",\n");
                        }

                        currentMonth++;

                        Month--;
                    }
                    currentMonth = 1;
                }


                return strBuilder.ToString();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                reader?.Close();
                this.semaphoreSlim.Release();
            }
        }

        /// <summary>
        /// 检查当前数据库是否和月份一致
        /// </summary>
        public void CheckDataBase()
        {
            theoreticallyDataPath = Path.Combine(DBDirectory, DateTime.Now.ToString("yyyyMM") + ".db");

            if (theoreticallyDataPath != this.filePath)
            {
                this.filePath = theoreticallyDataPath;

                CreateDB();

                //根据监控项名创建表格
                foreach (string monitorItem in _monitorItemList)
                {
                    CreateDataTable(monitorItem, new Dictionary<string, Type>()
                    {
                        { "Name",typeof(string) }, { "Date",typeof(DateTime) }, { "Value",typeof(double) },
                    });
                }
            }
        }

        /// <summary>
        /// 读取数据库数据
        /// </summary>
        /// <param name="title"></param>
        /// <returns></returns>
        public List<Tuple<DateTime, double>> ReadDate(string title)
        {
            List<Tuple<DateTime, double>> res = new List<Tuple<DateTime, double>>();
            SQLiteDataReader reader = null;
            this.semaphoreSlim.Wait();
            try
            {
                string sql = $"select * from {title} where Name='{title}' and Date Between @StartTime and @EndTime";

                SQLiteParameter[] param = new SQLiteParameter[]
                {
                    new SQLiteParameter("@StartTime",DateTime.Now.AddDays(-3)),
                    new SQLiteParameter("@EndTime" ,DateTime.Now),

                };
                reader = SqlLiteHelper.GetDataReader(sql, this.filePath, param);

                while (reader.Read())
                {
                    if (res.Count == 0)
                    {
                        res.Add(new Tuple<DateTime, double>(Convert.ToDateTime(reader["Date"]), Convert.ToDouble(reader["Value"])));
                    }
                    else
                    {
                        if (res[res.Count - 1].Item1.Minute != Convert.ToDateTime(reader["Date"]).Minute)
                        {
                            res.Add(new Tuple<DateTime, double>(Convert.ToDateTime(reader["Date"]), Convert.ToDouble(reader["Value"])));
                        }
                    }

                }
                return res;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                reader?.Close();
                this.semaphoreSlim.Release();
            }

        }

        /// <summary>
        /// 读取BBD光亮值
        /// </summary>
        /// <param name="isZ1"></param>
        /// <param name="lightValue"></param>
        public void GetBBDLightValue(bool isZ1, int lightValue)
        {
            if (isZ1)
            {
                this.z1LightValue = lightValue / 100.0;
            }
            else
            {
                this.z2LightValue = lightValue / 100.0;
            }
        }

        /// <summary>
        /// 光亮值改变时通知
        /// </summary>
        /// <param name="arg1"></param>
        /// <param name="arg2"></param>
        public void LightValueChange(bool arg1, int arg2)
        {
            GetBBDLightValue(arg1, arg2);
            BBDChanged?.Invoke(arg1, arg2);
        }

        ~VisualDataServicer()
        {
            this._cancellationTokenSource.Cancel();
        }
    }
}
