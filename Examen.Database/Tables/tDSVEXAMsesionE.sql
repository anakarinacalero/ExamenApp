CREATE TABLE tDSVEXAMsesionE
(
    sesion_id    INT       NOT NULL IDENTITY(1,1),
    user_id      INT       NOT NULL,
    started_at   DATETIME2 NOT NULL CONSTRAINT DF_tDSVEXAMsesionE_started_at DEFAULT SYSDATETIME(),
    completed_at DATETIME2 NULL,

    CONSTRAINT PK_tDSVEXAMsesionE PRIMARY KEY (sesion_id),
    CONSTRAINT FK_tDSVEXAMsesionE_Usuario
        FOREIGN KEY (user_id)
        REFERENCES tDSVUSRusuarioE (user_id)
);
