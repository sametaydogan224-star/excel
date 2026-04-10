-- IT Envanter Takip - Örnek SQL Server Şeması

CREATE TABLE Personel (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    SicilNo NVARCHAR(50) NOT NULL UNIQUE,
    AdSoyad NVARCHAR(150) NOT NULL,
    Departman NVARCHAR(100) NULL,
    Unvan NVARCHAR(100) NULL,
    Eposta NVARCHAR(150) NULL,
    AktifMi BIT NOT NULL DEFAULT(1),
    OlusturmaTarihi DATETIME2 NOT NULL DEFAULT(SYSDATETIME())
);

CREATE TABLE EnvanterVarlik (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    VarlikTipi NVARCHAR(100) NOT NULL,
    MarkaModel NVARCHAR(150) NULL,
    SeriNo NVARCHAR(100) NOT NULL UNIQUE,
    DemirbasNo NVARCHAR(100) NULL,
    Durum INT NOT NULL, -- 1:Stokta, 2:Zimmetli, 3:Arizali, 4:Hurda, 5:Kayip
    SatinAlimTarihi DATE NULL,
    Aciklama NVARCHAR(500) NULL
);

CREATE TABLE ZimmetKaydi (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PersonelId INT NOT NULL,
    EnvanterVarlikId INT NOT NULL,
    IslemTipi INT NOT NULL, -- 1:Teslim, 2:Iade, 3:Degisim, 4:ArizaGonderim
    IslemTarihi DATETIME2 NOT NULL DEFAULT(SYSDATETIME()),
    IslemYapanKullanici NVARCHAR(100) NOT NULL,
    Notlar NVARCHAR(500) NULL,
    CONSTRAINT FK_ZimmetKaydi_Personel FOREIGN KEY (PersonelId) REFERENCES Personel(Id),
    CONSTRAINT FK_ZimmetKaydi_EnvanterVarlik FOREIGN KEY (EnvanterVarlikId) REFERENCES EnvanterVarlik(Id)
);

CREATE TABLE ErisimBilgisi (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PersonelId INT NOT NULL,
    UzakMasaustuKullaniciAdi NVARCHAR(100) NULL,
    UzakMasaustuSifreSifreli NVARCHAR(500) NULL,
    EpostaAdresi NVARCHAR(150) NULL,
    EpostaSifreSifreli NVARCHAR(500) NULL,
    CONSTRAINT FK_ErisimBilgisi_Personel FOREIGN KEY (PersonelId) REFERENCES Personel(Id)
);

CREATE TABLE GirisCikisKarti (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PersonelId INT NOT NULL,
    KartSeriNo NVARCHAR(100) NOT NULL UNIQUE,
    AktifMi BIT NOT NULL DEFAULT(1),
    Notlar NVARCHAR(500) NULL,
    CONSTRAINT FK_GirisCikisKarti_Personel FOREIGN KEY (PersonelId) REFERENCES Personel(Id)
);
