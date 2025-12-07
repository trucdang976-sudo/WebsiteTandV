using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using WebTandV.Models;

namespace WebTandV.Models
{
    public class Review
    {
        [Key]
        public int Id { get; set; }             // Khóa chính
        
        [Required]
        [StringLength(100)]
        public string Username { get; set; }    // Tên người dùng
        public int Rating { get; set; }         // Điểm đánh giá 1-5
        public string Comment { get; set; }     // Bình luận
        public DateTime CreatedAt { get; set; }
    }
}