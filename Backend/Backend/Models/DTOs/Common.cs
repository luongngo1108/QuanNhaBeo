using System;
using System.Collections.Generic;

namespace Backend.Models.DTOs
{
    public class ReturnResult<T>
    {
        public T Result { get; set; }
        public string Message { get; set; } = "";
    }

    public class ReturnResult : ReturnResult<object>
    {
    }

    public class PageDTO
    {
        public int Size { get; set; } = 25;
        public int TotalElements { get; set; } = 0;
        public int TotalPages { get; set; } = 0;
        public int PageNumber { get; set; } = 0;
        public List<FilterMappingDTO> Filter { get; set; } = new List<FilterMappingDTO>();
        public List<object> Selected { get; set; } = new List<object>();
    }

    public class FilterMappingDTO
    {
        public object Value { get; set; }
        public object DateRange { get; set; }
        public string FilterType { get; set; } = "text";
        public string Prop { get; set; }
        public string Operator { get; set; } = "substring";
    }

    public class PagedDataDTO<T>
    {
        public List<T> Data { get; set; }
        public PageDTO Page { get; set; }
    }
}
