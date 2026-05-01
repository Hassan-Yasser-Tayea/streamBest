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
    public class GenreService :IGenreService
    {
        private readonly GenreRepositiry _genreRepositiry;
        public GenreService(string connectionString)
        {
            _genreRepositiry = new GenreRepositiry(connectionString);
        }
        public  async Task<List<GenreDTO>> GetGenres()
        {
            List<GenreEntity> GenreEntities = await _genreRepositiry.GetAll();

            if(GenreEntities.Count > 0)
            {
                return GenreMapper.ToDTO(GenreEntities);
            }else
            {
                return null;
            }
        }
    }
}