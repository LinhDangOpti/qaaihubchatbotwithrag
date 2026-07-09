using QBankApi.Model;
using Ericsson.Core.Helpers;

namespace Ericsson.Core.Tests.Helpers
{
    [TestFixture]
    public class QbankMediaHelpersTests
    {
        [Test]
        public void GetOriginalSizes_ShouldReturnCorrectDimensions_WhenMetadataExists()
        {
            // Arrange
            var media = new MediaResponse
            {
                Metadata =
                [
                    new MetaData
                    {
                        Data = new Dictionary<string, string>
                        {
                            { "QBankImageWidth", "1920" },
                            { "QBankImageHeight", "1080" }
                        }
                    }
                ]
            };

            // Act
            var result = media.GetOriginalSizes();

            // Assert
            Assert.That(result.Item1, Is.EqualTo(1920));
            Assert.That(result.Item2, Is.EqualTo(1080));
        }

        [Test]
        public void GetOriginalSizes_ShouldReturnZero_WhenMediaIsNull()
        {
            // Arrange
            MediaResponse? media = null;

            // Act
            var result = media.GetOriginalSizes();

            // Assert
            Assert.That(result.Item1, Is.EqualTo(0));
            Assert.That(result.Item2, Is.EqualTo(0));
        }


        [Test]
        public void GetRemoteFile_ShouldReturnOriginalTemplate_WhenNoSixteenByNineTemplateFound()
        {
            // Arrange
            var media = new MediaResponse
            {
                DeployedFiles =
                [
                    new DeploymentFile
                    {
                        ImageTemplateId = null,
                        DeploymentSiteId = 7
                    }
                ]
            };

            // Act
            var result = media.GetRemoteFile();

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.ImageTemplateId, Is.Null);
        }

        [Test]
        public void GetRemoteFile_ShouldReturnOriginalTemplate_WhenBothExist()
        {
            // Arrange
            var media = new MediaResponse
            {
                DeployedFiles =
                [
                    new DeploymentFile
                    {
                        ImageTemplateId = null,
                        DeploymentSiteId = 7
                    },

                    new DeploymentFile
                    {
                        ImageTemplateId = 8,
                        DeploymentSiteId = 7
                    }
                ]
            };

            // Act
            var result = media.GetRemoteFile();

            // Assert
            Assert.That(result.ImageTemplateId, Is.Null);
        }


        [Test]
        public void GetKalturaInfo_ShouldReturnCorrectInfo_WhenKalturaInfoExists()
        {
            // Arrange
            var media = new MediaResponse
            {
                PropertySets = new List<PropertySet>
                {
                    new()
                    {
                        Name = "Kaltura info",
                        Properties = new List<PropertyResponse>
                        {
                            new()
                            {
                                PropertyType = new PropertyType { SystemName = "kalturaid" },
                                Value = "12345"
                            },
                            new()
                            {
                                PropertyType = new PropertyType { SystemName = "kaltura_thumb" },
                                Value = "thumb_url"
                            },
                            new()
                            {
                                PropertyType = new PropertyType { SystemName = "kaltura_dataurl" },
                                Value = "data_url"
                            },
                            new()
                            {
                                PropertyType = new PropertyType { SystemName = "kaltura_download_url" },
                                Value = "download_url"
                            }
                        }
                    }
                }
            };

            // Act
            var result = media.GetKalturaInfo();

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.KalturaId, Is.EqualTo("12345"));
            Assert.That(result.Thumbnail, Is.EqualTo("thumb_url"));
            Assert.That(result.DataUrl, Is.EqualTo("data_url"));
            Assert.That(result.DownloadUrl, Is.EqualTo("download_url"));
        }

        [Test]
        public void GetKalturaInfo_ShouldReturnNull_WhenKalturaInfoDoesNotExist()
        {
            // Arrange
            var media = new MediaResponse
            {
                PropertySets = new List<PropertySet>()
            };

            // Act
            var result = media.GetKalturaInfo();

            // Assert
            Assert.That(result, Is.Null);
        }
    }
}