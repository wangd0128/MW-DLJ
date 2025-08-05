using MXSDC2023.Models.Alarm;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Common
{
    /// <summary>
    /// 更新报警信息辅助类
    /// </summary>
    public static class RefreshAlarmInfoHelper
    {
        private static readonly string TableName = "AlarmLookupTab";

        private static AlarmData _alarmData = new AlarmData();

        public static void ModifyData()
        {
            List<AlarmDataItem> alarmDataItemList = GenerateAlarmData();

            string filePath = System.IO.Path.Combine(Environment.CurrentDirectory, "DataBase", "MaxwellDatabase.db");

            ModifySelectTable(filePath, TableName, alarmDataItemList);
        }

        private static List<AlarmDataItem> GenerateAlarmData()
        {
            List<AlarmDataItem> alarmDataItemList = new List<AlarmDataItem>();

            string path = System.IO.Path.Combine(Environment.CurrentDirectory, "AlarmData.xml");

            if (File.Exists(path))
            {
                _alarmData.CopyValue(FileHelper.ReadXML<AlarmData>(path));
            }

            if (_alarmData != null)
            {
                if (_alarmData.AlarmDataList != null)
                {
                    foreach (var item in _alarmData.AlarmDataList)
                    {
                        alarmDataItemList.Add(item);
                    }
                }
            }

            return alarmDataItemList;
        }

        private static void ModifySelectTable(string filePath, string tableName, List<AlarmDataItem> alarmItemList)
        {
            string coloumHeader = "replace into " + tableName + " values (";
            using (SQLiteConnection sqliteConnection = new SQLiteConnection("data source=" + filePath))
            {
                sqliteConnection.Open();

                using (SQLiteCommand appendDataCmd = new SQLiteCommand(sqliteConnection))
                {
                    DbTransaction trans = sqliteConnection.BeginTransaction();
                    foreach (AlarmDataItem item in alarmItemList)
                    {
                        string alarmMessage = "'" + item.AlarmMessage + "'";
                        string alarmReason = "'" + item.AlarmReason + "'";
                        string alarmSolution = "'" + item.AlarmSolution + "'";
                        string alarmType = "'" + item.AlarmType + "'";
                        string alarmLevel = "'" + item.AlarmLevel + "'";
                        string insertCmd = string.Concat(new object[]
                        {
                            coloumHeader,
                            item.AlarmID,
                            ",",
                            alarmMessage,
                            ",",
                            alarmReason,
                            ",",
                            alarmSolution,
                            ",",
                            alarmType,
                            ",",
                            alarmLevel,
                            ")",
                        });
                        appendDataCmd.CommandText = insertCmd;
                        appendDataCmd.ExecuteNonQuery();
                    }
                    trans.Commit();
                }
                bool flag = sqliteConnection.State == ConnectionState.Open;
                if (flag)
                {
                    sqliteConnection.Close();
                }
            }
        }
    }
}
