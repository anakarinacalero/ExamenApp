CREATE TABLE tDSVEMPempleadoE
(
    employee_id  INT           NOT NULL IDENTITY(1,1),
    auth_id      INT           NOT NULL,
    first_name   NVARCHAR(100) NOT NULL,
    last_name    NVARCHAR(100) NOT NULL,
    birth_date   DATE          NOT NULL,
    job_position NVARCHAR(100) NOT NULL,
    role         NVARCHAR(50)  NOT NULL,
    photo_url    NVARCHAR(500) NULL,

    CONSTRAINT PK_tDSVEMPempleadoE      PRIMARY KEY (employee_id),
    CONSTRAINT UQ_tDSVEMPempleadoE_auth UNIQUE      (auth_id),
    CONSTRAINT FK_tDSVEMPempleadoE_Auth
        FOREIGN KEY (auth_id)
        REFERENCES tDSVAUTHcredencialE (auth_id)
);
