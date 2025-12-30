USE MvcUserDB;

-- Add missing columns if they don't exist
ALTER TABLE Users ADD COLUMN Role varchar(50) DEFAULT 'User';
ALTER TABLE Users ADD COLUMN ResetToken varchar(255) NULL;
ALTER TABLE Users ADD COLUMN ResetTokenExpiry datetime NULL;

-- Update existing users to have User role
UPDATE Users SET Role = 'User' WHERE Role IS NULL;