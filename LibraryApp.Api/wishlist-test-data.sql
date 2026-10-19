-- Local test data for GET /api/wishlist (PSF2F-44).
-- LOCAL DATABASE ONLY: it deletes all wishlist rows first.
USE LibraryAppDb;
SET NOCOUNT ON;

DELETE FROM WishlistVotes;
DELETE FROM WishlistRequests;

-- Open requests with votes (used to check sorting and hasVoted)
INSERT INTO WishlistRequests (Title, Author, CoverUrl, Status, RequestedAt, RequestedByUserId) VALUES
 ('Clean Code',               'Robert C. Martin', 'https://example.com/clean-code.jpg', 'Open', DATEADD(day, -10, SYSDATETIMEOFFSET()), 'anna'),
 ('Refactoring',              'Martin Fowler',    NULL,                                 'Open', DATEADD(day, -9,  SYSDATETIMEOFFSET()), 'jonas'),
 ('domain-Driven Design',     'Eric Evans',       NULL,                                 'Open', DATEADD(day, -8,  SYSDATETIMEOFFSET()), 'anna'),
 ('The Pragmatic Programmer', 'Hunt, Thomas',     NULL,                                 'Open', DATEADD(day, -7,  SYSDATETIMEOFFSET()), 'maksim'),
 ('Brand New Request',        'New Author',       NULL,                                 'Open', SYSDATETIMEOFFSET(),                     'petras');

-- Requests that must NOT appear (not Open), even with many votes
INSERT INTO WishlistRequests (Title, Author, CoverUrl, Status, RequestedAt, RequestedByUserId) VALUES
 ('Ordered Book',  'Someone', NULL, 'Ordered',   DATEADD(day, -5, SYSDATETIMEOFFSET()), 'anna'),
 ('Rejected Book', 'Someone', NULL, 'Rejected',  DATEADD(day, -5, SYSDATETIMEOFFSET()), 'anna'),
 ('Already Owned', 'Someone', NULL, 'InLibrary', DATEADD(day, -5, SYSDATETIMEOFFSET()), 'anna');

-- 25 filler open requests with no votes, so there are 2 pages (30 open in total)
DECLARE @i INT = 1;
WHILE @i <= 25
BEGIN
    INSERT INTO WishlistRequests (Title, Author, CoverUrl, Status, RequestedAt, RequestedByUserId)
    VALUES (CONCAT('Filler Book ', FORMAT(@i, '00')), 'Filler Author', NULL, 'Open',
            DATEADD(day, -20 - @i, SYSDATETIMEOFFSET()), 'seed');
    SET @i += 1;
END;

-- Votes
INSERT INTO WishlistVotes (WishlistRequestId, UserId)
SELECT r.Id, v.UserId
FROM (VALUES
    ('Clean Code', 'maksim'), ('Clean Code', 'anna'), ('Clean Code', 'jonas'),
    ('Refactoring', 'anna'), ('Refactoring', 'jonas'), ('Refactoring', 'petras'),
    ('domain-Driven Design', 'anna'),
    ('The Pragmatic Programmer', 'maksim'),
    ('Ordered Book', 'anna'), ('Ordered Book', 'jonas'), ('Ordered Book', 'petras'),
    ('Ordered Book', 'maksim'), ('Ordered Book', 'laura')
) AS v(Title, UserId)
JOIN WishlistRequests r ON r.Title = v.Title;

SELECT r.Id, r.Title, r.Status, COUNT(v.Id) AS Votes
FROM WishlistRequests r
LEFT JOIN WishlistVotes v ON v.WishlistRequestId = r.Id
GROUP BY r.Id, r.Title, r.Status
ORDER BY Votes DESC, r.Title;
