using System;
using NHibernate;
using FluentNHibernate.Cfg;
using FluentNHibernate.Cfg.Db;
using System.Reflection;
using System.Configuration;

namespace SBP2
{
    public static class DataLayer
    {
        private static ISessionFactory _sessionFactory;

        private static ISessionFactory SessionFactory
        {
            get
            {
                if (_sessionFactory == null)
                {
                    string serverIP = ConfigurationManager.AppSettings["serverIP"];
                    string port = ConfigurationManager.AppSettings["port"];
                    string imeBaze = ConfigurationManager.AppSettings["imeBaze"];

                    string username = ConfigurationManager.AppSettings["username"];
                    string sifra = ConfigurationManager.AppSettings["sifra"];

                    string connectionString =
                        $"Data Source=(DESCRIPTION=(ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST={serverIP})(PORT={port})))(CONNECT_DATA=(SERVER=DEDICATED)(SERVICE_NAME={imeBaze})));" +
                        $"User Id={username};Password={sifra};";

                    try
                    {
                        _sessionFactory = Fluently.Configure()
                            .Database(
                                OracleManagedDataClientConfiguration.Oracle10
                                .ConnectionString(connectionString)
                            )
                            .Mappings(m =>
                                m.FluentMappings.AddFromAssembly(Assembly.GetExecutingAssembly()))
                            .BuildSessionFactory();
                    }
                    catch (Exception ex)
                    {
                        string poruka = ex.ToString();

                        Exception inner = ex.InnerException;

                        while (inner != null)
                        {
                            poruka += "\n\n------------------\n";
                            poruka += inner.ToString();
                            inner = inner.InnerException;
                        }

                        MessageBox.Show(poruka);

                        throw;
                    }

                }

                return _sessionFactory;
            }
        }

        public static ISession OtvoriSesiju()
        {
            return SessionFactory.OpenSession();
        }

        public static ISession GetSession()
        {
            return SessionFactory.OpenSession();
        }
    }
}
