namespace Hotel.Properties {
    internal sealed partial class Settings : System.Configuration.ApplicationSettingsBase {
        private static readonly Settings instance = (Settings)Synchronized(new Settings());
        public static Settings Default { get { return instance; } }
        [System.Configuration.ApplicationScopedSetting]
        [System.Configuration.SpecialSetting(System.Configuration.SpecialSetting.ConnectionString)]
        [System.Configuration.DefaultSettingValue(@"Data Source=.;Initial Catalog=HotelDB;Integrated Security=True")]
        public string HotelDBConnectionString { get { return (string)this["HotelDBConnectionString"]; } }
    }
}

