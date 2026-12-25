# Menu: to do

- [ ] **Category order.** Add `Position` to `Category`, so "Pizze" can come before "Dolci". Today categories are sorted by name. (Model, validator, repository, migration)
- [ ] **Extra availability.** Add `IsAvailable` to `Extra`. Today an extra that runs out has to be deleted. (Model, migration)
- [ ] **Quick availability change.** Add a call that changes only `IsAvailable`. Today the whole dish has to be sent again. (Service, repository, controller)
- [ ] **Unique category names.** Reject two categories with the same name with a `409`. Today "Pizze" can be created twice. (Service, controller, migration)
