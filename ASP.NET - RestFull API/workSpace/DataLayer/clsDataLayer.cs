using workSpace.Module;

namespace workSpace.DataLayer
{
    public class clsDataLayer
    {
        public static List<clsModule> GetAllData()
        {
            int Count = 0;
            List<clsModule> Data = new List<clsModule>()
            {
                new clsModule {ID = ++Count, Name = "Hp", Price = 1000},
                new clsModule {ID = ++Count, Name = "MSI", Price = 1200},
                new clsModule {ID = ++Count, Name = "Lenovo", Price = 1400},
                new clsModule {ID = ++Count, Name = "Acer", Price = 1600},
                new clsModule {ID = ++Count, Name = "Asus ", Price = 1800},
                new clsModule {ID = ++Count, Name = "Gigabyte ", Price = 2000},
                new clsModule {ID = ++Count, Name = "Apple", Price = 4000},
                new clsModule {ID = ++Count, Name = "Microsoft ", Price = 5000},
                new clsModule {ID = ++Count, Name = "Huawei", Price = 8000},
                new clsModule {ID = ++Count, Name = "Dell", Price = 9000},
            };
            return Data;
        }
    }
}
