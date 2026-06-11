CREATE TABLE tDSVUSRusuarioE
(
    user_id    INT            NOT NULL IDENTITY(1,1),
    first_name NVARCHAR(100)  NOT NULL,
    last_name  NVARCHAR(100)  NOT NULL,
    auth_id    INT            NULL,
    role       VARCHAR(20)    NOT NULL,
    photo_url  NVARCHAR(MAX)  NULL,
    CONSTRAINT PK_tDSVUSRusuarioE      PRIMARY KEY (user_id),
    CONSTRAINT UQ_tDSVUSRusuarioE_auth UNIQUE      (auth_id),
    CONSTRAINT FK_tDSVUSRusuarioE_Auth
        FOREIGN KEY (auth_id)
        REFERENCES tDSVAUTHcredencialE (auth_id)
);
