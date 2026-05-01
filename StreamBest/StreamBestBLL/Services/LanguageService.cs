using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StreamBestBLL.DTOs;
using StreamBestBLL.Interfaces;
using StreamBestDAL.Entities;
using StreamBestDAL.Repositeries;
using StreamBestBLL.Mappers;


namespace StreamBestBAL.Services
{
    public class LanguageService : ILanguageService
    {
        private readonly LanguageRepositiry _languageRepositiry;
        public LanguageService(string connectionString) {
            _languageRepositiry = new LanguageRepositiry(connectionString);
        }
    public  async Task<List<LanguageDTO>> GetLanguages()
        {
            List<LanguageEntity> LanguageEntities = await  _languageRepositiry.GetAll();

            if(LanguageEntities.Count > 0)
            {
                return LanguageMapper.ToDTO(LanguageEntities);
            }else
            {
                return null;
            }
        }
    }
}
