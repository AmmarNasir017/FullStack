using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using WebAPI.Models;
using WebAPI.DAL;
using System.Collections.Generic;

namespace WebAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class CarsController : ControllerBase
	{
		// 1. GET: api/cars (READ)
		[HttpGet]
		public List<Car> GetCars()
		{
			var cars = new List<Car>();

			// "using var" keeps the connection open only until the function ends
			using var conn = Database.GetConnection();
			using var cmd = conn.CreateCommand();

			cmd.CommandText = "SELECT Id, Name, Price, Color FROM Cars";

			using var reader = cmd.ExecuteReader();
			while (reader.Read())
			{
				cars.Add(new Car
				{
					Id = reader.GetInt32(0),
					Name = reader.GetString(1),
					Price = reader.GetDecimal(2),
					Color = reader.IsDBNull(3) ? "" : reader.GetString(3)
				});
			}
			return cars;
		}

		// 2. POST: api/cars (CREATE)
		[HttpPost]
		public IActionResult CreateCar(Car car)
		{
			using var conn = Database.GetConnection();
			using var cmd = conn.CreateCommand();

			cmd.CommandText = "INSERT INTO Cars (Name, Price, Color) VALUES (@n, @p, @c)";
			cmd.Parameters.AddWithValue("@n", car.Name);
			cmd.Parameters.AddWithValue("@p", car.Price);
			cmd.Parameters.AddWithValue("@c", car.Color);

			cmd.ExecuteNonQuery();
			return Ok(new { message = "Car created successfully!" });
		}

		// 3. PUT: api/cars/5 (UPDATE)
		[HttpPut("{id}")]
		public IActionResult UpdateCar(int id, Car car)
		{
			using var conn = Database.GetConnection();
			using var cmd = conn.CreateCommand();

			cmd.CommandText = "UPDATE Cars SET Name=@n, Price=@p, Color=@c WHERE Id=@id";
			cmd.Parameters.AddWithValue("@n", car.Name);
			cmd.Parameters.AddWithValue("@p", car.Price);
			cmd.Parameters.AddWithValue("@c", car.Color);
			cmd.Parameters.AddWithValue("@id", id);

			int rowsAffected = cmd.ExecuteNonQuery();

			if (rowsAffected == 0) return NotFound("Car not found");
			return Ok(new { message = "Car updated successfully!" });
		}

		// 4. DELETE: api/cars/5 (DELETE)
		[HttpDelete("{id}")]
		public IActionResult DeleteCar(int id)
		{
			using var conn = Database.GetConnection();
			using var cmd = conn.CreateCommand();

			cmd.CommandText = "DELETE FROM Cars WHERE Id=@id";
			cmd.Parameters.AddWithValue("@id", id);

			int rowsAffected = cmd.ExecuteNonQuery();

			if (rowsAffected == 0) return NotFound("Car not found");
			return Ok(new { message = "Car deleted successfully!" });
		}
	}
}