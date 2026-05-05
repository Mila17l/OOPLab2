using System;
using System.Collections.Generic;
using Npgsql;
using OOPLab2.Models;

namespace OOPLab2
{
    public class Operations
    {
        public List<Device> GetAll()
        {
            var devices = new List<Device>();

            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT d.deviceid, d.name, d.isactive, d.powerconsumption,
                           s.sensorid, s.sensortype, s.pollingfrequency, 
                           s.minthreshold, s.maxthreshold,
                           a.actuatorid, a.impacttype, a.power, a.mode
                    FROM device d
                    LEFT JOIN sensor s ON d.deviceid = s.deviceid
                    LEFT JOIN actuator a ON d.deviceid = a.deviceid";

                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        if (reader["sensorid"] != DBNull.Value)
                        {
                            devices.Add(MapToSensor(reader));
                        }
                        else if (reader["actuatorid"] != DBNull.Value)
                        {
                            devices.Add(MapToActuator(reader));
                        }
                    }
                }
            }

            return devices;
        }

        public Device GetById(int id)
        {
            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT d.deviceid, d.name, d.isactive, d.powerconsumption,
                           s.sensorid, s.sensortype, s.pollingfrequency, 
                           s.minthreshold, s.maxthreshold,
                           a.actuatorid, a.impacttype, a.power, a.mode
                    FROM device d
                    LEFT JOIN sensor s ON d.deviceid = s.deviceid
                    LEFT JOIN actuator a ON d.deviceid = a.deviceid
                    WHERE d.deviceid = @id";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            if (reader["sensorid"] != DBNull.Value)
                                return MapToSensor(reader);
                            else if (reader["actuatorid"] != DBNull.Value)
                                return MapToActuator(reader);
                        }
                    }
                }
            }

            return null;
        }

        public void Add(Device device)
        {
            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        int deviceId;

                        // Вставляем в device
                        string deviceSql = @"
                            INSERT INTO device (name, isactive, powerconsumption)
                            VALUES (@name, @isActive, @power)
                            RETURNING deviceid";

                        using (var cmd = new NpgsqlCommand(deviceSql, conn))
                        {
                            cmd.Parameters.AddWithValue("@name", device.Name);
                            cmd.Parameters.AddWithValue("@isActive", device.IsActive);
                            cmd.Parameters.AddWithValue("@power", device.PowerConsumption);
                            deviceId = (int)cmd.ExecuteScalar();
                        }

                        // Если Sensor
                        if (device is Sensor sensor)
                        {
                            string sensorSql = @"
                                INSERT INTO sensor 
                                (deviceid, sensortype, pollingfrequency, minthreshold, maxthreshold)
                                VALUES (@deviceId, @type, @freq, @min, @max)";

                            using (var cmd = new NpgsqlCommand(sensorSql, conn))
                            {
                                cmd.Parameters.AddWithValue("@deviceId", deviceId);
                                cmd.Parameters.AddWithValue("@type", sensor.SensorType);
                                cmd.Parameters.AddWithValue("@freq", sensor.PollingFrequency);
                                cmd.Parameters.AddWithValue("@min", sensor.MinThreshold);
                                cmd.Parameters.AddWithValue("@max", sensor.MaxThreshold);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        // Если Actuator
                        else if (device is Actuator actuator)
                        {
                            string actuatorSql = @"
                                INSERT INTO actuator 
                                (deviceid, impacttype, power, mode)
                                VALUES (@deviceId, @type, @power, @mode)";

                            using (var cmd = new NpgsqlCommand(actuatorSql, conn))
                            {
                                cmd.Parameters.AddWithValue("@deviceId", deviceId);
                                cmd.Parameters.AddWithValue("@type", actuator.ImpactType);
                                cmd.Parameters.AddWithValue("@power", actuator.Power);
                                cmd.Parameters.AddWithValue("@mode", actuator.Mode);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        device.DeviceId = deviceId;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public void Update(Device device)
        {
            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Обновляем device
                        string deviceSql = @"
                            UPDATE device
                            SET name = @name,
                                isactive = @isActive,
                                powerconsumption = @power
                            WHERE deviceid = @id";

                        using (var cmd = new NpgsqlCommand(deviceSql, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", device.DeviceId);
                            cmd.Parameters.AddWithValue("@name", device.Name);
                            cmd.Parameters.AddWithValue("@isActive", device.IsActive);
                            cmd.Parameters.AddWithValue("@power", device.PowerConsumption);
                            cmd.ExecuteNonQuery();
                        }

                        // Обновляем sensor или actuator
                        if (device is Sensor sensor)
                        {
                            string sensorSql = @"
                                UPDATE sensor
                                SET sensortype = @type,
                                    pollingfrequency = @freq,
                                    minthreshold = @min,
                                    maxthreshold = @max
                                WHERE deviceid = @id";

                            using (var cmd = new NpgsqlCommand(sensorSql, conn))
                            {
                                cmd.Parameters.AddWithValue("@id", device.DeviceId);
                                cmd.Parameters.AddWithValue("@type", sensor.SensorType);
                                cmd.Parameters.AddWithValue("@freq", sensor.PollingFrequency);
                                cmd.Parameters.AddWithValue("@min", sensor.MinThreshold);
                                cmd.Parameters.AddWithValue("@max", sensor.MaxThreshold);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else if (device is Actuator actuator)
                        {
                            string actuatorSql = @"
                                UPDATE actuator
                                SET impacttype = @type,
                                    power = @power,
                                    mode = @mode
                                WHERE deviceid = @id";

                            using (var cmd = new NpgsqlCommand(actuatorSql, conn))
                            {
                                cmd.Parameters.AddWithValue("@id", device.DeviceId);
                                cmd.Parameters.AddWithValue("@type", actuator.ImpactType);
                                cmd.Parameters.AddWithValue("@power", actuator.Power);
                                cmd.Parameters.AddWithValue("@mode", actuator.Mode);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public void Delete(int deviceId)
        {
            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string sql = @"DELETE FROM device WHERE deviceid = @id";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", deviceId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private Sensor MapToSensor(NpgsqlDataReader reader)
        {
            return new Sensor
            {
                DeviceId = Convert.ToInt32(reader["deviceid"]),
                Name = reader["name"].ToString(),
                IsActive = Convert.ToBoolean(reader["isactive"]),
                PowerConsumption = Convert.ToDecimal(reader["powerconsumption"]),
                SensorId = Convert.ToInt32(reader["sensorid"]),
                SensorType = reader["sensortype"].ToString(),
                PollingFrequency = Convert.ToInt32(reader["pollingfrequency"]),
                MinThreshold = Convert.ToDecimal(reader["minthreshold"]),
                MaxThreshold = Convert.ToDecimal(reader["maxthreshold"])
            };
        }

        private Actuator MapToActuator(NpgsqlDataReader reader)
        {
            return new Actuator
            {
                DeviceId = Convert.ToInt32(reader["deviceid"]),
                Name = reader["name"].ToString(),
                IsActive = Convert.ToBoolean(reader["isactive"]),
                PowerConsumption = Convert.ToDecimal(reader["powerconsumption"]),
                ActuatorId = Convert.ToInt32(reader["actuatorid"]),
                ImpactType = reader["impacttype"].ToString(),
                Power = Convert.ToDecimal(reader["power"]),
                Mode = reader["mode"].ToString()
            };
        }
    }
}