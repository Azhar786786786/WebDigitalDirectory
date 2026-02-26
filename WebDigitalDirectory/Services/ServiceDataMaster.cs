using Microsoft.EntityFrameworkCore;
using WebDigitalDirectory.Data;
using WebDigitalDirectory.Data.Entities;
using WebDigitalDirectory.Interfaces;

namespace WebDigitalDirectory.Services
{
    public class ServiceDataMaster : IServiceManager
    {
        private readonly DigitalDirectoryDbContext _dbContext;

        public ServiceDataMaster(DigitalDirectoryDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public ServiceMaster AddNewService(ServiceMaster serviceItem)
        {
            _dbContext.ServiceMaster.Add(serviceItem);  // pass the table object 
            _dbContext.SaveChanges();
            return serviceItem;

        }

        public string DeleteService(int serviceId)
        {
            throw new NotImplementedException();
        }

        public List<ServiceMaster> GetServiceLists()
        {
            throw new NotImplementedException();
        }

        public ServiceMaster UpdateService(int serviceId, Data.Entities.ServiceMaster serviceItem)
        {
            throw new NotImplementedException();
        }

        List<Data.Entities.ServiceMaster> IServiceManager.GetServiceLists()
        {
            var userResponse = _dbContext.ServiceMaster.ToList();
            if (userResponse != null)
            {
                return userResponse;
            }
            else
            {
                return null;
            }
        }

        Data.Entities.ServiceMaster IServiceManager.UpdateService(int serviceId, Data.Entities.ServiceMaster serviceItem)
        {
            throw new NotImplementedException();
        }
    }
}
