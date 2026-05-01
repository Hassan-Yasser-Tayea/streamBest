using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StreamBestBLL.Interfaces;
using StreamBestBLL.Services;
using StreamBestDAL.Entities;
using StreamBestDAL.Repositeries;

namespace StreamBestBAL.Services
{
    public class MovieService : ContentService,IMovieService
    {
        private readonly MovieRepository _movieRepositity;
        public MovieService(string connectionString) { 
            _movieRepositity = new MovieRepository(connectionString);
        }
        public  async Task<List<MovieEntity>> GetAll()
        {
            return await _movieRepositity.GetMovies();
        }

        public  async Task<MovieEntity> Get(int MovieID)
        {
            return await _movieRepositity.GetMovie(MovieID);
        }

        public  async Task<bool> Delete(int MovieID)
        {
            return false;
        }
        public  async Task<int> Add(MovieEntity NewMovie)
        {
        
            return await _movieRepositity.AddMovie(NewMovie);
        }

        public async Task<bool> Update(MovieEntity UpdatedMovie)
        {
        
            return await _movieRepositity.UpdateMovie(UpdatedMovie);
        }
        public  async Task<bool> DeleteMovie(int MovieID)
        {
            return await _movieRepositity.DeleteMovie(MovieID);
        }
        
    }
}
