export type CustomerNote = {
    id: number,
    customerId : number,
    text : string,
    createdAt : string
};

export type CreateCustomerNoteRequest = {
    text : string
};

export type UpdateCustomerNoteRequest = {
  text: string
}