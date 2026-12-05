using System;
using NHibernate;
using FluentNHibernate.Cfg;
using FluentNHibernate.Cfg.Db;
using System.Reflection;
using System.Configuration;
using SBP_VideoStreaming.Mapiranja;

namespace SBP_VideoStreaming
{
    public static class DataLayer
    {
        private static ISessionFactory? _sessionFactory;
        private static readonly object objLock = new object();

        public static ISession GetSession()
        {
            if (_sessionFactory == null)
            {
                lock (objLock)
                {
                    if (_sessionFactory == null)
                        _sessionFactory = CreateSessionFactory();
                }
            }

            return _sessionFactory.OpenSession();
        }

        private static string GetSetting(string key)
        {
            return ConfigurationManager.AppSettings[key]
                   ?? throw new ConfigurationErrorsException($"Nedostaje '{key}' konfiguracija.");
        }

        private static ISessionFactory CreateSessionFactory()
        {
            string serverIP = GetSetting("server");
            string port = GetSetting("port");
            string dbName = GetSetting("dbName");

            string username = GetSetting("username");
            string password = GetSetting("password");

            try
            {
                string connectionString =
                    $"Data Source=(DESCRIPTION=(ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST={serverIP})(PORT={port})))(CONNECT_DATA=(SERVER=DEDICATED)(SERVICE_NAME={dbName})));" +
                    $"User Id={username};Password={password};";

                _sessionFactory = Fluently.Configure()
                    .Database(
                        OracleManagedDataClientConfiguration.Oracle10
                        .ConnectionString(connectionString)
                    )
                    .Mappings(m => m.FluentMappings.AddFromAssemblyOf<SadrzajMap>())
                    .BuildSessionFactory();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Nhibernate greska");
                throw;
            }

            return _sessionFactory;
        }
    }
}
