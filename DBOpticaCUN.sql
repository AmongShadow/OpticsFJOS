--USE master
--DROP DATABASE Optics

--CREATE DATABASE Optics
--USE Optics

-- Tabla de perfiles de usuario (admin, doctor, paciente, etc.)
CREATE TABLE Profiles (
    IdProfile INT PRIMARY KEY IDENTITY(1,1),									-- Identificador único del perfil
    ProfileName VARCHAR(100) NOT NULL,											-- Nombre del perfil (Ej: Admin, Doctor)
    Status BIT NOT NULL															-- Activo (1) / Inactivo (0)
);

INSERT INTO Profiles VALUES
('SuperAdministrador',1),
('Administrador',1),
('Optómetra',1),
('Paciente',1)

--Tabla tipos de documento
CREATE TABLE DocumentTypes (
    IdDocumentType INT PRIMARY KEY IDENTITY(1,1),								-- Identificador del tipo de documento
    Name VARCHAR(50) NOT NULL,													-- Nombre del documento
    Status BIT NOT NULL															-- Activo (1) / Inactivo (0)
);

INSERT INTO DocumentTypes VALUES
('CC (Cédula de Ciudadanía)',1),
('TI (Tarjeta de Identidad)',1),
('NIT (Número de Identificación Tributaria)',1),
('RC (Registro Civil)',1),
('PP (Pasaporte)',1),
('CE (Cédula de Extranjería)',1),
('TE (Tarjeta de Extranjería)',1),
('PEP (Permiso Especial de Permanencia)',1)

-- Tabla catálogo de Estado Civil
CREATE TABLE MaritalStatuses (
    IdMaritalStatus INT PRIMARY KEY IDENTITY(1,1),								-- Identificador del estado civil
    Name VARCHAR(50) NOT NULL,													-- Nombre del estado civil
    Status BIT NOT NULL															-- Activo (1) / Inactivo (0)
);

INSERT INTO MaritalStatuses (Name, Status) VALUES
('Soltero', 1),
('Casado', 1),
('Unión Libre', 1),
('Divorciado', 1),
('Viudo', 1);

-- Tabla catálogo de Géneros
CREATE TABLE Genders (
    IdGender INT PRIMARY KEY IDENTITY(1,1),										-- Identificador del genero
    Name VARCHAR(10) NOT NULL,													-- Nombre del genero
    Status BIT NOT NULL															-- Activo (1) / Inactivo (0)
);

INSERT INTO Genders (Name, Status) VALUES
('Masculino', 1),
('Femenino', 1),
('Otro', 1);

-- Tabla catálogo de Tipo de Vinculación
CREATE TABLE LinkageTypes (
    IdLinkageType INT PRIMARY KEY IDENTITY(1,1),								-- Identificador del tipo de vinculacion
    Name VARCHAR(50) NOT NULL,													-- Nombre del tipo de vinculacion
    Status BIT NOT NULL															-- Activo (1) / Inactivo (0)
);

INSERT INTO LinkageTypes (Name, Status) VALUES
('Cotizante', 1),
('Beneficiario', 1),
('Adicional', 1),
('Pensionado', 1),
('Otro', 1);

-- Tabla catálogo de Parentescos
CREATE TABLE Relationships (
    IdRelationship INT PRIMARY KEY IDENTITY(1,1),								-- Identificador del parentesco
    Name VARCHAR(50) NOT NULL,													-- Nombre del parentesco
    Status BIT NOT NULL															-- Activo (1) / Inactivo (0)
);

-- Insertar valores de ejemplo
INSERT INTO Relationships (Name, Status) VALUES
('Padre', 1),
('Madre', 1),
('Hermano(a)', 1),
('Hijo(a)', 1),
('Tutor', 1),
('Abuelo(a)', 1),
('Tío(a)', 1),
('Primo(a)', 1),
('Otro', 1);

-- Tabla de usuarios del sistema
CREATE TABLE Users (
    IdUser UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),						-- Identificador único del usuario (GUID)
	IdDocumentType INT NOT NULL,												-- Tipo de documento
	DocumentNumber VARCHAR(50) NOT NULL,										-- Número de documento
	FirstName VARCHAR(100) NOT NULL,											-- Nombres del paciente
    LastName VARCHAR(100) NOT NULL,												-- Apellidos del paciente
    Email VARCHAR(100) NOT NULL,												-- Correo electrónico de acceso
    Password VARCHAR(500) NOT NULL,												-- Contraseña (encriptada o hasheada)
    Profile INT NOT NULL,														-- ID del perfil (relación con Profiles)
    Status BIT NOT NULL,														-- Activo (1) / Inactivo (0)
    CreateDate DATETIME NOT NULL,												-- Fecha de creación del usuario
    ModifyDate DATETIME NULL,													-- Fecha de última modificación
	CONSTRAINT UQ_Users_DocumentNumber UNIQUE (DocumentNumber),					-- Registro unico Documento
    CONSTRAINT UQ_Users_Email UNIQUE (Email),									-- Registro unico Correo
    FOREIGN KEY (Profile) REFERENCES Profiles(IdProfile),						-- Relación con tabla Profiles
	FOREIGN KEY (IdDocumentType) REFERENCES DocumentTypes(IdDocumentType)		-- Relación con tabla tipos de documento
);

--Contraseña de usuario (Seb4$DiazC)
INSERT INTO Users (IdDocumentType, DocumentNumber, FirstName, LastName, Email, Password, Profile, Status, CreateDate) VALUES 
(1, 1013683763, 'Sebastian', 'Diaz Cardenas', 'sebastian.diazc@cun.edu.co', '$2a$11$I6RDP5W44nNvBw7U7tv5iuckkVBIBbCggchzOl4.qNy3X.bmonjEO', 1, 1, GETDATE())

-- Tabla de pacientes registrados
CREATE TABLE Patients (
    IdPatient INT PRIMARY KEY IDENTITY(1,1) NOT NULL,							-- Identificador único del paciente
    Age INT NOT NULL,															-- Edad
    Eps VARCHAR(100) NULL,														-- EPS (entidad promotora de salud)
    Phone VARCHAR(50) NULL,														-- Número de contacto
    Address VARCHAR(255) NULL,													-- Dirección del paciente
    IdUser UNIQUEIDENTIFIER NOT NULL,											-- Usuario asociado (relación con Users)
    BirthDate DATE NULL,														-- Fecha de nacimiento
    IdGender INT NULL,															-- Género (relación con Genders)
    IdMaritalStatus INT NULL,													-- Estado civil (relación con MaritalStatuses)
    Occupation VARCHAR(100) NULL,												-- Ocupación
    CompanionName VARCHAR(100) NULL,											-- Nombre del acompañante
    CompanionPhone VARCHAR(50) NULL,											-- Teléfono del acompañante
    ResponsibleName VARCHAR(100) NULL,											-- Nombre del responsable
    ResponsiblePhone VARCHAR(50) NULL,											-- Teléfono del responsable
    IdResponsibleRelationship INT NULL,											-- Parentesco del responsable (relación con Relationships)
    IdLinkageType INT NULL,														-- Tipo de vinculación (relación con LinkageTypes)
    CreateDate DATETIME NOT NULL,												-- Fecha de registro del paciente
    ModifyDate DATETIME NULL,													-- Fecha de última modificación
    FOREIGN KEY (IdUser) REFERENCES Users(IdUser),								-- Relación con tabla Users
    FOREIGN KEY (IdGender) REFERENCES Genders(IdGender),						-- Relación con tabla Genders
    FOREIGN KEY (IdMaritalStatus) REFERENCES MaritalStatuses(IdMaritalStatus),	-- Relación con tabla Matital Status
    FOREIGN KEY (IdLinkageType) REFERENCES LinkageTypes(IdLinkageType),			-- Relación con tabla LinkageTypes
	FOREIGN KEY (IdResponsibleRelationship) REFERENCES Relationships(IdRelationship)	-- Relación con tabla Relationships
);

-- Catálogo de tipos de lentes
CREATE TABLE LensTypes (
    IdLensType INT PRIMARY KEY IDENTITY(1,1) NOT NULL,							-- Identificador del tipo de lente
    Name VARCHAR(100) NOT NULL,													-- Nombre del lente (Ej: Antirreflejo)
    Description VARCHAR(255),													-- Descripción opcional
    Price DECIMAL(10,2) NOT NULL,												-- Precio del lente
    Status BIT NOT NULL															-- Activo/Inactivo
);

INSERT INTO LensTypes (Name, Description, Price, Status) VALUES
('CR – 39 Bifocales blancos', 'Bifocales', 130000, 1),
('CR – 39 Blancos', 'Visión sencilla', 60000, 1),
('CR – 39 más Ar Azul (Blue)', 'Visión sencilla con antirreflejo azul', 150000, 1),
('CR – 39 más Ar verde', 'Visión sencilla con antirreflejo verde', 120000, 1),
('Policarbonato con Ar Azul (Blue)', 'Visión sencilla con AR azul', 170000, 1),
('Policarbonato con Ar Verde', 'Visión sencilla con AR verde', 140000, 1),
('Transitions CR - 39 última generación', 'Fotocromático transitions CR-39', 460000, 1),
('Transitions CR - 39 última generación con Ar Azul (Blue)', 'Transitions con AR Azul', 480000, 1),
('Fotocromático CR - 39 con Ar Azul (Blue)', 'Fotocromático AR Azul', 250000, 1),
('Fotocromático policarbonato con Ar Azul (Blue)', 'Policarbonato fotocromático AR Azul', 280000, 1),
('Transitions CR-39 gris última generación', 'Transitions gris CR-39', 530000, 1),
('Transitions policarbonato gris última generación', 'Policarbonato transitions gris', 600000, 1),
('CR - 39 Bifocales con Ar verde', 'Bifocales con AR verde', 200000, 1),
('CR - 39 Bifocales con Ar Azul (Blue)', 'Bifocales con AR Azul', 200000, 1),
('1.56 CR - 39 Bifocales fotocromáticos', 'Bifocales 1.56 fotocromáticos', 260000, 1),
('1.56 Bifocales fotocromáticos con Ar verde', 'Bifocales 1.56 con AR verde', 300000, 1),
('1.56 Bifocales fotocromáticos con Ar Azul (Blue)', 'Bifocales 1.56 con AR Azul', 300000, 1),
('Progresivos CR - 39 gama media digital blancos', 'Progresivos CR-39 gama media', 220000, 1),
('Progresivos CR - 39 gama baja digital blancos', 'Progresivos CR-39 gama baja', 200000, 1),
('Progresivos policarbonatos gama baja digital blancos', 'Progresivos policarbonato baja gama', 220000, 1),
('Progresivos policarbonatos gama media digital blancos', 'Progresivos policarbonato media gama', 250000, 1),
('Progresivos CR - 39 gama baja con Ar Azul (Blue)', 'Progresivo baja gama AR Azul', 250000, 1),
('Progresivos CR - 39 gama baja con Ar verde', 'Progresivo baja gama AR verde', 250000, 1),
('Progresivos policarbonatos gama media con Ar Azul (Blue)', 'Progresivos AR Azul media gama', 300000, 1),
('Progresivos policarbonatos gama media con Ar verde', 'Progresivos AR verde media gama', 300000, 1),
('Progresivos CR - 39 gama media con Ar Azul (Blue)', 'Progresivo CR-39 media gama AR Azul', 300000, 1),
('Progresivos CR - 39 gama media con Ar verde', 'Progresivo CR-39 media gama AR verde', 300000, 1),
('Progresivo CR-39 gama alta blanco talla digital', 'Gama alta CR-39 blanco', 290000, 1),
('Progresivo policarbonato gama alta talla digital', 'Policarbonato gama alta', 300000, 1),
('Progresivo gris CR-39 transitions gama alta talla digital', 'Transitions gris CR-39 alta gama', 620000, 1),
('Progresivos gris CR-39 transitions gama media', 'Transitions gris gama media', 600000, 1),
('Lentes alto índice talla digital visión sencilla', 'Visión sencilla alto índice', 250000, 1),
('Progresivo gris CR-39 transitions gama baja', 'Transitions gris baja gama', 580000, 1),
('Policarbonato tallado blanco visión sencilla', 'Tallado blanco', 150000, 1),
('Policarbonato tallado con Ar Verde', 'Tallado AR verde', 200000, 1),
('Policarbonato tallado con Ar Azul (Blue)', 'Tallado AR Azul', 200000, 1),
('Progresivo CR-39 gama premium transitions talla digital blancos', 'Transitions premium CR-39', 350000, 1),
('Progresivos CR-39 gama premium transitions última generación', 'Transitions premium CR-39 última gen', 700000, 1),
('Progresivos policarbonato gama premium talla digital blancos', 'Policarbonato premium blanco', 370000, 1);

-- Tabla de prescripciones ópticas
CREATE TABLE Prescriptions (
    IdPrescription INT PRIMARY KEY IDENTITY(1,1) NOT NULL,					-- Identificador de la receta
    IdPatient INT NOT NULL,													-- Paciente relacionado
    RightEyeSphereFar DECIMAL(5,2) NULL,									-- Esfera del ojo derecho (lejos)
    LeftEyeSphereFar DECIMAL(5,2) NULL,										-- Esfera del ojo izquierdo (lejos)
    RightEyeCylinderFar DECIMAL(5,2) NULL,									-- Cilindro del ojo derecho (lejos)
    LeftEyeCylinderFar DECIMAL(5,2) NULL,									-- Cilindro del ojo izquierdo (lejos)
    RightEyeAxisFar INT NULL,												-- Eje del ojo derecho (lejos)
    LeftEyeAxisFar INT NULL,												-- Eje del ojo izquierdo (lejos)
    RightEyeVisualAcuityFar VARCHAR(10) NULL,								-- Agudeza visual del ojo derecho (lejos)
    LeftEyeVisualAcuityFar VARCHAR(10) NULL,								-- Agudeza visual del ojo izquierdo (lejos)
    RightEyeSphereNear DECIMAL(5,2) NULL,									-- Esfera del ojo derecho (cerca)
    LeftEyeSphereNear DECIMAL(5,2) NULL,									-- Esfera del ojo izquierdo (cerca)
    RightEyeCylinderNear DECIMAL(5,2) NULL,									-- Cilindro del ojo derecho (cerca)
    LeftEyeCylinderNear DECIMAL(5,2) NULL,									-- Cilindro del ojo izquierdo (cerca)
    RightEyeAxisNear INT NULL,												-- Eje del ojo derecho (cerca)
    LeftEyeAxisNear INT NULL,												-- Eje del ojo izquierdo (cerca)
    RightEyeVisualAcuityNear VARCHAR(10) NULL,								-- Agudeza visual del ojo derecho (cerca)
    LeftEyeVisualAcuityNear VARCHAR(10) NULL,								-- Agudeza visual del ojo izquierdo (cerca)
    Diagnosis VARCHAR(255) NULL,											-- Diagnóstico clínico
    Observations TEXT NULL,													-- Observaciones adicionales
    IdLensType INT NOT NULL,												-- Tipo de lente recetado (monofocal, bifocal, etc.)
	CreatedBy UNIQUEIDENTIFIER NOT NULL,									-- Usuario que creó la receta (relacionado con tabla Users)
    CreateDate DATETIME NOT NULL,											-- Fecha de emisión de la receta
    FOREIGN KEY (IdPatient) REFERENCES Patients(IdPatient),					-- Relación con tabla Patients
	FOREIGN KEY (IdLensType) REFERENCES LensTypes(IdLensType),				-- Relación con tabla LensTypes
	FOREIGN KEY (CreatedBy) REFERENCES Users(IdUser)						-- Relación con tabla Users
);

-- Catálogo de tipos de monturas/gafas
CREATE TABLE GlassesTypes (
    IdGlassesType INT PRIMARY KEY IDENTITY(1,1) NOT NULL,						-- Identificador del tipo de gafa
    Name VARCHAR(100) NOT NULL,													-- Nombre de la montura
    Description VARCHAR(255),													-- Descripción de estilo o material
    Price DECIMAL(10,2) NOT NULL,												-- Precio de la gafa
    Status BIT NOT NULL															-- Activo/Inactivo
);

INSERT INTO GlassesTypes (Name, Description, Price, Status) VALUES
('Gucci', 'Montura importada de lujo', 950000, 1),
('Burberry', 'Montura clásica y elegante', 870000, 1),
('Ray Ban', 'Montura icónica, varios estilos disponibles', 520000, 1),
('Dior', 'Montura de alta costura', 980000, 1),
('Diesel', 'Montura moderna y resistente', 430000, 1),
('Levi’s', 'Montura casual para uso diario', 390000, 1),
('Nike', 'Montura deportiva y ligera', 410000, 1),
('Carrera', 'Montura deportiva de alta calidad', 470000, 1),
('Emporio Armani', 'Montura sofisticada', 880000, 1),
('Carolina Herrera', 'Montura elegante femenina', 910000, 1),
('Louis Vuitton', 'Montura exclusiva de diseñador', 1150000, 1),
('Lacoste', 'Montura casual con estilo francés', 540000, 1),
('Salvatore Ferragamo', 'Montura premium italiana', 1020000, 1),
('Dolce & Gabbana', 'Montura de moda italiana', 950000, 1),
('Russel', 'Montura económica de buena calidad', 320000, 1),
('Montura Tres Piezas', 'Montura ligera de tres piezas', 290000, 1),
('Fiorelia', 'Montura nacional elegante', 280000, 1),
('Allweek', 'Montura resistente y cómoda', 250000, 1),
('Gutian', 'Montura clásica nacional', 260000, 1),
('Fendi', 'Montura de alta moda italiana', 970000, 1),
('TR90', 'Montura ultra ligera y flexible', 230000, 1),
('Hashtag', 'Montura juvenil y moderna', 240000, 1),
('Nacional', 'Montura nacional económica', 200000, 1),
('Picceto', 'Montura nacional versátil', 210000, 1),
('Neo', 'Montura de diseño contemporáneo', 220000, 1),
('Seima', 'Montura cómoda y ligera', 230000, 1),
('Tamar', 'Montura nacional casual', 225000, 1),
('Streep', 'Montura de moda juvenil', 235000, 1);

--Formas de Pago
CREATE TABLE PaymentMethods (
    IdPaymentMethod INT PRIMARY KEY IDENTITY(1,1),								-- Identificador del tipó de pago
    Name VARCHAR(100) NOT NULL,													-- Nombre del tipo de pago
    Status BIT NOT NULL															-- Activo/Inactivo
);

INSERT INTO PaymentMethods VALUES 
('Efectivo',1),
('Tarjeta (Visa, Débito, MasterCard)',1),
('NEQUI',1),
('DAVIPLATA',1)

-- Facturas de compra generadas
CREATE TABLE Invoices (
    IdInvoice INT PRIMARY KEY IDENTITY(1,1) NOT NULL,							-- Identificador único de factura
    IdPatient INT NOT NULL,														-- Paciente que realizó la compra
    IdPrescription INT NULL,													-- Receta relacionada
    IdLensType INT NULL,														-- Lente seleccionado (opcional)
    IdGlassesType INT NULL,														-- Gafa seleccionada (opcional)
	ConsultationFee DECIMAL(12,2) NULL,											-- Valor consulta
    TotalAmount DECIMAL(12,2) NOT NULL,											-- Total de la factura
    IdPaymentMethod INT NOT NULL,												-- Nuevo campo relacionado
    PaymentProofImage VARBINARY(MAX) NULL,										-- Imagen del comprobante (opcional)
	ImageType VARCHAR(10) NULL,													-- Tipo de imagen (ej: PNG, JPG)
    CreateDate DATETIME NOT NULL,											    -- Fecha de emisión de factura
    ModifyDate DATETIME NULL,												    -- Fecha de modificación
    FOREIGN KEY (IdPatient) REFERENCES Patients(IdPatient),						-- Relación con paciente
    FOREIGN KEY (IdPrescription) REFERENCES Prescriptions(IdPrescription),		-- Relación con preescripcionesmedica
    FOREIGN KEY (IdLensType) REFERENCES LensTypes(IdLensType),					-- Relación con Tipos de lente
    FOREIGN KEY (IdGlassesType) REFERENCES GlassesTypes(IdGlassesType),			-- Relación con Tipos de gafas
	FOREIGN KEY (IdPaymentMethod) REFERENCES PaymentMethods(IdPaymentMethod)	-- Relacion con tipos de pago
);

--Tablas de imagenes Lentes y Monturas
CREATE TABLE ProductImages (
    IdImage INT PRIMARY KEY IDENTITY(1,1) NOT NULL,								-- ID único de imagen
    IdLensType INT NULL,														-- Relación opcional a lentes
    IdGlassesType INT NULL,														-- Relación opcional a monturas
    Image VARBINARY(MAX) NOT NULL,												-- Imagen codificada en base64
    ImageType VARCHAR(10) NOT NULL,												-- Tipo de imagen (ej: PNG, JPG)
    CreateDate DATETIME NOT NULL DEFAULT GETDATE(),								-- Fecha de creación
    CONSTRAINT FK_ProductImages_Lens FOREIGN KEY (IdLensType) REFERENCES LensTypes(IdLensType),
    CONSTRAINT FK_ProductImages_Glasses FOREIGN KEY (IdGlassesType) REFERENCES GlassesTypes(IdGlassesType),
    CONSTRAINT CHK_OneProduct CHECK (
        (IdLensType IS NOT NULL AND IdGlassesType IS NULL) OR
        (IdLensType IS NULL AND IdGlassesType IS NOT NULL)
    )
);