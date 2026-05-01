using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using StreamBestDAL.Entities;
using StreamBestDAL.Interfaces;

namespace StreamBestDAL.Repositeries
{
    public class MovieRepository : IMovieRepositiry
    {
        private readonly string _connectionString;
        public MovieRepository(string connectionString)
        {
            _connectionString = connectionString;
        }
        public  async Task<MovieEntity> GetMovie(int MovieID)
        {
            await using SqlConnection conn = new SqlConnection(_connectionString);
            MovieEntity Movie = null;
    string Query = @"select M.MovieID,Genres.Name as GenreName,
	   Countries.Name as CountryName,
	   Languages.Name as LanguageName
       ,Con.ReleaseYear,Con.Cast,
       Con.TrailerURL,Con.PosterURL,Con.RatingAverage,
	   Vid.VideoURL_480,Vid.VideoURL_720,Vid.VideoURL_1080
	   ,Vid.Title,Vid.Description,
	   Vid.ViewCount,Vid.Duration,Vid.IsTrailer
from Movies as M
		inner join Contents as Con on Con.MovieID=M.MovieID
		full outer join Videos  as Vid on M.VideoID = Vid.VideoID
        inner join Genres on Genres.GenreID=Con.GenreID
         inner join Countries on Countries.CountryID= Con.CountryID
         inner join Languages on Languages.LanguageID=Con.LanguageID
where M.MovieID=@MovieID and M.IsDeleted=0";

        await using SqlCommand cmd = new SqlCommand(Query, conn);
            cmd.Parameters.Add("@MovieID", SqlDbType.Int).Value = MovieID;
            await conn.OpenAsync();
            await using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                 Movie = new MovieEntity()
                {
                     MovieID = Convert.ToInt32(reader["MovieID"]),
                     GenreName = reader["GenreName"].ToString(),
                     CountryName = reader["CountryName"].ToString(),
                     LanguageName = reader["LanguageName"].ToString(),
                     ReleaseYear = Convert.ToInt32(reader["ReleaseYear"]),
                     Cast = reader["Cast"].ToString(),
                     TrailerURL = reader["TrailerURL"].ToString(),
                     PosterURL = reader["PosterURL"].ToString(),
                     RatingAverage = Convert.ToSingle(reader["RatingAverage"]),
                     VideoURL_480 = reader["VideoURL_480"].ToString(),
                     VideoURL_720 = reader["VideoURL_720"].ToString(),
                     VideoURL_1080 = reader["VideoURL_1080"].ToString(),
                     Title = reader["Title"].ToString(),
                     Description = reader["Description"].ToString(),
                     ViewCount = Convert.ToInt32(reader["ViewCount"]),
                     Duration = reader["Duration"].ToString(),
                     IsTrailer = Convert.ToBoolean(reader["IsTrailer"])
                 };
            };
            return Movie;
        }
        public async Task<List<MovieEntity>> GetMovies()
        {
            await using SqlConnection conn = new SqlConnection(_connectionString);
            List<MovieEntity> Movies = new List<MovieEntity>();

            string Query = @"select M.MovieID,Genres.Name as GenreName,
	   Countries.Name as CountryName,
	   Languages.Name as LanguageName
       ,Con.ReleaseYear,Con.Cast,
       Con.TrailerURL,Con.PosterURL,Con.RatingAverage,
	   Vid.VideoURL_480,Vid.VideoURL_720,Vid.VideoURL_1080
	   ,Vid.Title,Vid.Description,
	   Vid.ViewCount,Vid.Duration,Vid.IsTrailer
from Movies as M
		inner join Contents as Con on Con.MovieID=M.MovieID
		full outer join Videos  as Vid on M.VideoID = Vid.VideoID
        inner join Genres on Genres.GenreID=Con.GenreID
         inner join Countries on Countries.CountryID= Con.CountryID
         inner join Languages on Languages.LanguageID=Con.LanguageID";

            await using SqlCommand cmd = new SqlCommand(Query, conn);
            await conn.OpenAsync();
            await using SqlDataReader reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                MovieEntity Movie = new MovieEntity()
                {
                    MovieID = Convert.ToInt32(reader["MovieID"]),
                    GenreName = reader["GenreName"].ToString(),
                    CountryName = reader["CountryName"].ToString(),
                    LanguageName = reader["LanguageName"].ToString(),
                    ReleaseYear = Convert.ToInt32(reader["ReleaseYear"]),
                    Cast = reader["Cast"].ToString(),
                    TrailerURL = reader["TrailerURL"].ToString(),
                    PosterURL = reader["PosterURL"].ToString(),
                    RatingAverage = Convert.ToSingle(reader["RatingAverage"]),
                    VideoURL_480 = reader["VideoURL_480"].ToString(),
                    VideoURL_720 = reader["VideoURL_720"].ToString(),
                    VideoURL_1080 = reader["VideoURL_1080"].ToString(),
                    Title = reader["Title"].ToString(),
                    Description = reader["Description"].ToString(),
                    ViewCount = Convert.ToInt32(reader["ViewCount"]),
                    Duration = reader["Duration"].ToString(),
                    IsTrailer = Convert.ToBoolean(reader["IsTrailer"])
                };
                Movies.Add(Movie);
            };
            return Movies;
        }
        public  async Task<int> AddMovie(MovieEntity NewMovie)
        {
          await using SqlConnection conn = new SqlConnection(_connectionString);
        string Query = @"BEGIN TRANSACTION;
                        BEGIN TRY

                        declare @NewVidoID INT;
                        insert Videos(Title,Description) values(@Title,@Description);
                        set @NewVidoID=SCOPE_IDENTITY()

                        declare @NewMovieID INT;
                        insert into Movies(VideoID) values(@NewVidoID);
                        set @NewMovieID=SCOPE_IDENTITY();

                        insert into Contents
                        (MovieID,ContentType,GenreID,CountryID,
                        LanguageID,Cast,
                        ReleaseYear,SeasonCount)
                        values(@NewMovieID,'Movie',@GenreID,@CountryID
                        ,@LanguageID,@Cast,@ReleaseYear,@SeasonCount);

                        select SCOPE_IDENTITY();
                            COMMIT TRANSACTION; 
                        END TRY

                        BEGIN CATCH
                            ROLLBACK TRANSACTION;
                        END CATCH;";
            await using SqlCommand cmd = new SqlCommand(Query, conn);
            cmd.Parameters.Add("@GenreID", SqlDbType.Int).Value = NewMovie.GenreID;
            cmd.Parameters.Add("@CountryID", SqlDbType.Int).Value = NewMovie.CountryID;
            cmd.Parameters.Add("@LanguageID", SqlDbType.Int).Value = NewMovie.LanguageID;
            cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = NewMovie.Title;
            cmd.Parameters.Add("@Description", SqlDbType.NVarChar, 200).Value = NewMovie.Description;
            cmd.Parameters.Add("ReleaseYear", SqlDbType.Int).Value = NewMovie.ReleaseYear;
            cmd.Parameters.Add("@Cast", SqlDbType.NVarChar, 200).Value = NewMovie.Cast;
            cmd.Parameters.Add("@SeasonCount", SqlDbType.NVarChar, 200).Value = NewMovie.SeasonCount;
            await conn.OpenAsync();
             object NewID =await cmd.ExecuteScalarAsync();
           if(NewID !=null)
           {
                return Convert.ToInt32(NewID);
           }else
           {
                return -1;
           }
        }

        public  async Task<bool> UpdateMovie(MovieEntity UpdatedMovie)
        {
            await using SqlConnection conn = new SqlConnection(_connectionString);
            string Query = @"BEGIN TRY
                            BEGIN TRANSACTION;

                           update Contents
                        set GenreID=@GenreID,
	                        CountryID=@CountryID,
	                        LanguageID=@LangaugeID,
	                        Title=@Title,
	                        Description=@Description,
	                        ReleaseYear=@ReleaseYear,
	                        Cast=@Cast,
	                        SeasonCount=@SeasonCount
	                        where MovieID=@MovieID and IsDeleted=0

	                        update V
	                        set V.duration=@Duration
	                        from Videos as V
	                        inner join Movies as M on M.VideoID=V.VideoID
	                        where M.MovieID=@MovieID and V.IsDeleted=0

                            COMMIT TRANSACTION;
                        END TRY
                        BEGIN CATCH
                            ROLLBACK TRANSACTION;
                        END CATCH;";
            await using SqlCommand cmd = new SqlCommand(Query, conn);
            cmd.Parameters.Add("@MovieID", SqlDbType.Int).Value = UpdatedMovie.MovieID;
            cmd.Parameters.Add("@GenreID", SqlDbType.Int).Value = UpdatedMovie.GenreID;
            cmd.Parameters.Add("@CountryID", SqlDbType.Int).Value = UpdatedMovie.CountryID;
            cmd.Parameters.Add("@LangaugeID", SqlDbType.Int).Value = UpdatedMovie.LanguageID;
            cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = UpdatedMovie.Title;
            cmd.Parameters.Add("@Description", SqlDbType.NVarChar, 200).Value = UpdatedMovie.Description;
            cmd.Parameters.Add("@Duration", SqlDbType.NVarChar, 20).Value = UpdatedMovie.Duration;
            cmd.Parameters.Add("@ReleaseYear", SqlDbType.Int).Value = UpdatedMovie.ReleaseYear;
            cmd.Parameters.Add("@SeasonCount", SqlDbType.Int).Value = UpdatedMovie.SeasonCount;
            cmd.Parameters.Add("@Cast", SqlDbType.NVarChar, 200).Value = UpdatedMovie.Cast;
            await conn.OpenAsync();
            int RowsAffected = await cmd.ExecuteNonQueryAsync();
            if (RowsAffected > 0)
                return true;
            else
                return false;

        }

        public  async Task<bool> DeleteMovie(int MovieID)
        {
            await using SqlConnection conn = new SqlConnection(_connectionString);
            string Query = @"update Movies
                                set IsDeleted=1
                                where MovieID=@MovieID and IsDeleted=0;";

            await using SqlCommand cmd = new SqlCommand(Query, conn);
            cmd.Parameters.Add("@MovieID", SqlDbType.Int).Value = MovieID;

            await conn.OpenAsync();

            int RowsAffected = await cmd.ExecuteNonQueryAsync();
            if(RowsAffected > 0) 
                return true;
            else
                return false;
        }
    }
}