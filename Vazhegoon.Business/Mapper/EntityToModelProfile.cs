using AutoMapper;
using Vazhegoon.Business.Interop.Models;
using Vazhegoon.DAL.Interop.Entities;
using Vazhegoon.Infra.Models.Queries;
using System;
using System.Collections.Generic;
using System.Text;

namespace Vazhegoon.Business.Mapper
{
    public class EntityToModelProfile : Profile
    {
        public EntityToModelProfile()
        {
            CreateMap<TblUser, UserModel>();           
            CreateMap<TblWord, WordModel>();
        }
    }
}
