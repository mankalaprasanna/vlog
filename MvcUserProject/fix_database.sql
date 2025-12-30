USE MvcUserDB;
ALTER TABLE Users ADD COLUMN Role varchar(50) DEFAULT 'User';
ALTER TABLE Users ADD COLUMN ResetToken varchar(255) NULL;
ALTER TABLE Users ADD COLUMN ResetTokenExpiry datetime NULL;