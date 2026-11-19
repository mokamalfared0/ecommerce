using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Common.Enums;

namespace COMMON.HELPERS
{
	public class ApiResponse<T>
	{
		public string? Message { get; set; }
		public dynamic? Data { get; set; }
		public ResponseStatusCode StatusCode { get; set; }

		public ApiResponse(T data, ResponseStatusCode statusCode, string? message = null)
		{
			Message = message;
			StatusCode = statusCode;
			Data = data;
		}

		public ApiResponse(T data, ResponseStatusCode statusCode, int count, string? message = null)
		{
			Message = message;
			StatusCode = statusCode;
			Data = new CollectionResponse<T>(data, count);
		}
	}

	public class CollectionResponse<T>
	{
		public T? Collection { get; set; }
		public int Count { get; set; }

		public CollectionResponse(T? list, int count = 0)
		{
			Collection = list;
			Count = count;
		}
	}
}
