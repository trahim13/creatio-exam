
create or replace view "UsrVwContactAgeDays" as
select
    "Id" as "UsrId",
    "Name" as "UsrName",
    "BirthDate" as "UsrBirthDate",
    (current_date - "BirthDate") as "UsrAgeDays",
	"Id" as "UsrContactId"
from "Contact";
