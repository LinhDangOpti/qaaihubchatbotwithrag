using EPiServer.Forms.Implementation.Elements;
using Ericsson.Core.Models.Blocks.Forms.Validators;
using Microsoft.AspNetCore.Http;
using Moq;

namespace Ericsson.Core.Tests.Forms;

public class UploadFileNameValidatorTest : BaseTest
{
    private readonly UploadFileNameValidator _uploadFileNameValidator = new();

    [Test]
    public void Validate_CorrectFileNameCharacter_ShouldBeValid()
    {
        // Arrange
        var mockFile1 = new Mock<IFormFile>();
        mockFile1.Setup(f => f.FileName).Returns("correct_file_name.txt");

        var mockFile2 = new Mock<IFormFile>();
        mockFile2.Setup(f => f.FileName).Returns("another-valid-name.pdf");

        var files = new List<IFormFile> { mockFile1.Object, mockFile2.Object };

        var mockFileCollection = new Mock<IFormFileCollection>();
        mockFileCollection.Setup(fc => fc.GetEnumerator()).Returns(files.GetEnumerator());

        var fileUploadElementBlock = new Mock<FileUploadElementBlock>();
        fileUploadElementBlock.Setup(f => f.GetSubmittedValue()).Returns(files);
        
        var result = _uploadFileNameValidator.Validate(fileUploadElementBlock.Object);
        
        Assert.That(result, Is.True);
    }
    
    [Test]
    public void Validate_InCorrectFileNameCharacter_ShouldBeInValid()
    {
        // Arrange
        var mockFile1 = new Mock<IFormFile>();
        mockFile1.Setup(f => f.FileName).Returns("correct_file_name.txt");

        var mockFile2 = new Mock<IFormFile>();
        mockFile2.Setup(f => f.FileName).Returns("(incorrect)-file-name.pdf");

        var files = new List<IFormFile> { mockFile1.Object, mockFile2.Object };

        var mockFileCollection = new Mock<IFormFileCollection>();
        mockFileCollection.Setup(fc => fc.GetEnumerator()).Returns(files.GetEnumerator());

        var fileUploadElementBlock = new Mock<FileUploadElementBlock>();
        fileUploadElementBlock.Setup(f => f.GetSubmittedValue()).Returns(files);
        
        var result = _uploadFileNameValidator.Validate(fileUploadElementBlock.Object);
        
        Assert.That(result, Is.False);
    }
    
}