--DROP TABLE eri.HostnameMapping

CREATE TABLE eri.HostnameMapping
(
	Id int Identity(1,1) PRIMARY KEY,
	FromHost nvarchar(255) NULL,
	ToHost nvarchar(255) NULL,
	IsActive bit NOT NULL,
	LastModifiedAtUtc datetime NOT NULL,
	LastModifiedBy nvarchar(255) NOT NULL
)

--DELETE FROM eri.HostnameMapping
-- SELECT * FROM eri.HostnameMapping
INSERT INTO eri.HostnameMapping (FromHost, ToHost, IsActive, LastModifiedAtUtc, LastModifiedBy)
VALUES
	('www-ca.dxp.ericsson.net', 'www.ericsson.ca',									0, (SELECT GETUTCDATE()), 'edrtnia'),
	('www.dxp.ericsson.net', 'www.ericsson.com',									0, (SELECT GETUTCDATE()), 'edrtnia'),
	('www-lg.dxp.ericsson.net', 'www.ericssonlg.com',								0, (SELECT GETUTCDATE()), 'edrtnia'),
	('iot.dxp.ericsson.net', 'iot.developer.ericsson.com',							0, (SELECT GETUTCDATE()), 'edrtnia'),
	('wireless.dxp.ericsson.net', 'wirelessoffice.ericsson.com',					0, (SELECT GETUTCDATE()), 'edrtnia'),
	('wcm.dxp.ericsson.net', 'wcm.ericsson.net',									0, (SELECT GETUTCDATE()), 'edrtnia'),
	('wcm-ca.dxp.ericsson.net', 'wcm-ca.ericsson.net',								0, (SELECT GETUTCDATE()), 'edrtnia'),
	('wcm-kr.dxp.ericsson.net', 'wcm-kr.ericsson.net',								0, (SELECT GETUTCDATE()), 'edrtnia'),
	('wcm-iot.dxp.ericsson.net', 'wcm-iotdeveloper.ericsson.net',					0, (SELECT GETUTCDATE()), 'edrtnia'),
	('wcm-wireless.dxp.ericsson.net', 'wcm-wirelessoffice.ericsson.net',			0, (SELECT GETUTCDATE()), 'edrtnia'),
	('ewstest-ca.dxp.ericsson.net', 'ewstest.ericsson.ca',							0, (SELECT GETUTCDATE()), 'edrtnia'),
	('ewstest.dxp.ericsson.net', 'ewstest.ericsson.com',							0, (SELECT GETUTCDATE()), 'edrtnia'),
	('ewstest-lg.dxp.ericsson.net', 'ewstest.ericssonlg.com',						0, (SELECT GETUTCDATE()), 'edrtnia'),
	('ewstest-iot.dxp.ericsson.net', 'ewstest-iot.developer.ericsson.com',			0, (SELECT GETUTCDATE()), 'edrtnia'),
	('ewstest-wireless.dxp.ericsson.net', 'ewstest.wirelessoffice.ericsson.com',	0, (SELECT GETUTCDATE()), 'edrtnia'),
	('wcm-iot-acc.dxp.ericsson.net', 'wcm-iotdeveloper-acc.ericsson.net',			0, (SELECT GETUTCDATE()), 'edrtnia'),
	('wcm-kr-acc.dxp.ericsson.net', 'wcm-kr-acc.ericsson.net',						0, (SELECT GETUTCDATE()), 'edrtnia'),
	('wcm-ca-acc.dxp.ericsson.net', 'wcm-ca-acc.ericsson.net',						0, (SELECT GETUTCDATE()), 'edrtnia'),
	('wcm-acc.dxp.ericsson.net', 'wcm-acc.ericsson.net',							0, (SELECT GETUTCDATE()), 'edrtnia'),
	('wcm-wireless-acc.dxp.ericsson.net', 'wcm-wirelessoffice-acc.ericsson.net',	0, (SELECT GETUTCDATE()), 'edrtnia'),
	('wcm-test.dxp.ericsson.net', 'wcm-test.ericsson.net',							0, (SELECT GETUTCDATE()), 'edrtnia'),
	('wcm-ca-test.dxp.ericsson.net', 'wcm-ca-test.ericsson.net',					0, (SELECT GETUTCDATE()), 'edrtnia'),
	('wcm-wireless-test.dxp.ericsson.net', 'wcm-wirelessoffice-test.ericsson.net',	0, (SELECT GETUTCDATE()), 'edrtnia'),
	('wcm-iot-test.dxp.ericsson.net', 'wcm-iotdeveloper-test.ericsson.net',			0, (SELECT GETUTCDATE()), 'edrtnia'),
	('wcm-kr-test.dxp.ericsson.net', 'wcm-kr-test.ericsson.net',					0, (SELECT GETUTCDATE()), 'edrtnia')


	--SELECT * FROM eri.HostnameMapping