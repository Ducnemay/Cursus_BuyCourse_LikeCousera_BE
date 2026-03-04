using AutoMapper;
using Azure.Messaging;
using Cursus.DTOs.AccountDTO;
using Cursus.Models;
using Cursus_Data.Models.DTOs.AccountDTO;
using Cursus_Data.Models.DTOs.CartDTO;
using Cursus_Data.Models.DTOs.CourseDTO;
using Cursus_Data.Models.DTOs.LessonDTO;
using Cursus_Data.Models.DTOs.OrderDetailDTO;
using Cursus_Data.Models.DTOs.ReviewDTO;
using Cursus_Data.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cursus_Data.Models.DTOs.Mapping
{
    public class MappingProfile : Profile
    {
       public MappingProfile()
        {
            CreateMap<Course, UpdateCourseDTO>(); 
            CreateMap<UpdateCourseDTO, Course>();
            CreateMap<Course, AddCourseDTO>();
            CreateMap<AddCourseDTO, Course>();
            CreateMap<GetCourseDTO, Course>();
            CreateMap<Course,GetCourseDTO>();
            CreateMap<ChatInBoxDTO, Messages>();
            CreateMap<Messages, ChatInBoxDTO>();

            CreateMap<Messages, ChatDTO>()
                 .ForMember(dest => dest.From, opt => opt.MapFrom(src => src.Sender.UserName))  // Adjust as necessary
                 .ForMember(dest => dest.To, opt => opt.MapFrom(src => src.Receiver.UserName))  // Adjust as necessary
                 .ForMember(dest => dest.Content, opt => opt.MapFrom(src => src.Content))
                 .ForMember(dest => dest.Time, opt => opt.MapFrom(src => src.Timestamp));
            CreateMap<ChatDTO, Messages>();
            CreateMap<Messages, Messages>();
            CreateMap<ChatDTO, Messages>();
            CreateMap<AccountChatDTO, Messages>();
            CreateMap<AccountChatDTO, Account>();
            CreateMap<Account, AccountChatDTO>();
            CreateMap<Messages, AccountChatDTO>();


            CreateMap<GetCourseDTO, UpdateCourseDTO>();
            CreateMap<GetCourseDTO, RemoveCourseDTO>();
            CreateMap<Course, RemoveCourseDTO>();
            CreateMap<AddLessonDTO, Lesson>();
            CreateMap<Lesson, AddLessonDTO>();
            CreateMap<AddQuizDTO, Quiz>();
            CreateMap<Question, QuestionDTO>();
            CreateMap<Answer, AddAnswerDTO>();
            CreateMap<Quiz, AddQuizDTO>();

            CreateMap<AddReviewDTO, Review>();
            CreateMap<Review, UpdateReviewDTO>();
            CreateMap<CourseOfAccoutDTO, CourseOfAccount>();
            CreateMap<CourseOfAccount, CourseOfAccoutDTO>();

            CreateMap<CartDetail, CartDetailDTO>();
            CreateMap<OrderDetail, GetOrderDetailDTO>();
            CreateMap<Mark, MarkDTO>();
            CreateMap<Response, ResponseDTO>();

    }
    }
}
