using AutoMapper;
using FileManagement.Application.DTOs;
using FileManagement.Core.Entities;

namespace FileManagement.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // FileEntity ↔ FileDto
            CreateMap<FileEntity, FileDto>()
                .ForMember(dest => dest.Extension, opt => opt.MapFrom(src => src.FileExtension ?? string.Empty))
                .ForMember(dest => dest.SizeInBytes, opt => opt.MapFrom(src => src.SizeInBytes))
                .ReverseMap()
                .ForMember(dest => dest.FileExtension, opt => opt.MapFrom(src => src.Extension))
                .ForMember(dest => dest.SizeInBytes, opt => opt.MapFrom(src => src.SizeInBytes))
                .ForMember(dest => dest.Folder, opt => opt.Ignore()); // Prevent circular reference

            // Folder ↔ FolderDto
            CreateMap<Folder, FolderDto>()
                .ForMember(dest => dest.ParentId, opt => opt.MapFrom(src => src.ParentFolderId))
                .ReverseMap()
                .ForMember(dest => dest.ParentFolder, opt => opt.Ignore()) // Prevent circular reference
                .ForMember(dest => dest.Files, opt => opt.Ignore()) // Handled by FileEntity mapping
                .ForMember(dest => dest.SubFolders, opt => opt.Ignore()); // Handled by recursive mapping
        }
    }
}